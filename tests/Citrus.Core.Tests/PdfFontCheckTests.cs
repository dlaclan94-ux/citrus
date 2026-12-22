using System.IO.Compression;
using System.Text;
using Citrus.Core;

namespace Citrus.Core.Tests;

public class PdfFontCheckTests
{
    const string CidInfo = "/CIDSystemInfo<</Registry(Adobe)/Ordering(Identity)/Supplement 0>>";

    // 한글 2022 가 OTF 글꼴을 쓴 문서에 실제로 적는 모양
    const string BrokenType0 = "<</Type/Font/Subtype/Type0/BaseFont/Pretendard/Name/F1>>";

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Type0_font_without_descendants_is_broken(bool compressed) =>
        Assert.Equal(["Pretendard"], Inspect(compressed, BrokenType0).BrokenFonts);

    [Fact]
    public void Cid_font_marked_as_type1_is_broken() =>
        Assert.Equal(["KoPub"], Inspect(true, $"<</Type/Font/Subtype/Type1/BaseFont/KoPub{CidInfo}>>").BrokenFonts);

    [Fact]
    public void Same_font_is_reported_once() =>
        Assert.Single(Inspect(true, BrokenType0, BrokenType0).BrokenFonts);

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Proper_fonts_are_fine(bool compressed)
    {
        var report = Inspect(compressed,
            "<</Type/Font/Subtype/Type0/BaseFont/HCRBatang/Encoding/Identity-H/DescendantFonts[5 0 R]>>",
            $"<</Type/Font/Subtype/CIDFontType2/BaseFont/HCRBatang{CidInfo}>>",
            "<</Type/Font/Subtype/Type1/BaseFont/Helvetica>>",
            "<</Type/Font/Subtype/TrueType/BaseFont/MalgunGothic>>");

        Assert.Empty(report.BrokenFonts);
        Assert.Equal(1, report.Pages);
    }

    static PdfFontReport Inspect(bool compressed, params string[] fonts)
    {
        var path = Path.GetTempFileName();
        try
        {
            File.WriteAllBytes(path, Pdf(compressed, fonts));
            return PdfFontCheck.Inspect(path);
        }
        finally
        {
            File.Delete(path);
        }
    }

    /// <summary>한 쪽짜리 PDF. 글꼴은 4번부터. compressed 면 한글처럼 압축한 개체 묶음(ObjStm) 안에 넣는다.</summary>
    static byte[] Pdf(bool compressed, string[] fonts)
    {
        var file = new MemoryStream();
        void Text(string s) => file.Write(Encoding.ASCII.GetBytes(s));
        var links = string.Concat(fonts.Select((_, i) => $"/F{i} {i + 4} 0 R"));
        string[] page =
        [
            "<</Type/Catalog/Pages 2 0 R>>",
            "<</Type/Pages/Kids[3 0 R]/Count 1>>",
            $"<</Type/Page/Parent 2 0 R/MediaBox[0 0 595 842]/Resources<</Font<<{links}>>>>>>",
        ];
        Text("%PDF-1.5\n");
        var rows = new List<(int Type, int A, int B)> { (0, 0, 255) };
        void Plain(int number, string body)
        {
            rows.Add((1, (int)file.Position, 0));
            Text($"{number} 0 obj\n{body}\nendobj\n");
        }
        for (var i = 0; i < page.Length; i++)
            Plain(i + 1, page[i]);

        var next = 4 + fonts.Length;
        if (!compressed)
        {
            for (var i = 0; i < fonts.Length; i++)
                Plain(4 + i, fonts[i]);
        }
        else
        {
            var container = next++;
            var index = "";
            var offset = 0;
            for (var i = 0; i < fonts.Length; i++)
            {
                index += $"{4 + i} {offset} ";
                offset += fonts[i].Length + 1;
                rows.Add((2, container, i));
            }
            var packed = Deflate(Encoding.ASCII.GetBytes(index + string.Join("\n", fonts)));
            rows.Add((1, (int)file.Position, 0));
            Text($"{container} 0 obj\n<</Type/ObjStm/N {fonts.Length}/First {index.Length}/Filter/FlateDecode/Length {packed.Length}>>\nstream\n");
            file.Write(packed);
            Text("\nendstream\nendobj\n");
        }

        var start = (int)file.Position;
        rows.Add((1, start, 0));
        var table = Deflate(rows.SelectMany(r => new[] { (byte)r.Type, (byte)(r.A >> 8), (byte)r.A, (byte)r.B }).ToArray());
        Text($"{next} 0 obj\n<</Type/XRef/Size {next + 1}/W[1 2 1]/Root 1 0 R/Filter/FlateDecode/Length {table.Length}>>\nstream\n");
        file.Write(table);
        Text($"\nendstream\nendobj\nstartxref\n{start}\n%%EOF\n");
        return file.ToArray();
    }

    static byte[] Deflate(byte[] data)
    {
        var result = new MemoryStream();
        using (var zlib = new ZLibStream(result, CompressionLevel.Optimal, leaveOpen: true))
            zlib.Write(data);
        return result.ToArray();
    }
}
