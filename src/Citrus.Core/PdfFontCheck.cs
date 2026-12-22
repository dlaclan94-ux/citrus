using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;

namespace Citrus.Core;

/// <param name="Pages">쪽 수</param>
/// <param name="BrokenFonts">글자가 깨져 보이는 글꼴 이름. 없으면 빈 목록.</param>
public sealed record PdfFontReport(int Pages, IReadOnlyList<string> BrokenFonts);

/// <summary>
/// 한글이 PDF 에 잘못 넣은 글꼴을 찾는다. 한글 2022 는 OTF 글꼴(Pretendard 등)을 쓴 문서를 저장할 때
/// 글자 모양과 이어지지 않는 글꼴 정보만 적어, 보는 프로그램에 따라 글자가 사라지거나 네모·엉뚱한 글자로 나온다.
/// </summary>
public static class PdfFontCheck
{
    public static PdfFontReport Inspect(string path)
    {
        using var pdf = PdfReader.Open(path, PdfDocumentOpenMode.Import);
        var broken = pdf.Internals.GetAllObjects()
            .OfType<PdfDictionary>()
            .Where(IsBroken)
            .Select(font => font.Elements.GetName("/BaseFont").TrimStart('/'))
            .Distinct()
            .ToList();
        return new PdfFontReport(pdf.PageCount, broken);
    }

    static bool IsBroken(PdfDictionary item) => item.Elements.GetName("/Subtype") switch
    {
        // 합성 글꼴인데 실제 글자 모양을 담은 글꼴이 이어져 있지 않다
        "/Type0" => !item.Elements.ContainsKey("/DescendantFonts"),
        // CID 글꼴은 CIDFontType0 이나 CIDFontType2 여야 한다
        "/Type1" => item.Elements.ContainsKey("/CIDSystemInfo"),
        _ => false,
    };
}
