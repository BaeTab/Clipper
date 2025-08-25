using System;
using System.Collections.Generic;

namespace Clipper.Models;

public class ClipItem
{
    public long Id { get; set; }
    public ClipType Type { get; set; }
    public string? Text { get; set; }          // 일반 텍스트 (HTML일 경우 추출된 plain)
    public string? Html { get; set; }          // 원본 HTML (필요 시 로드)
    public string? ImagePath { get; set; }     // 이미지 캐시 경로
    public string? FilesJson { get; set; }     // 파일 드롭 (경로 배열 JSON)
    public DateTime CreatedUtc { get; set; }
    public DateTime UpdatedUtc { get; set; }
    public int DuplicateCount { get; set; } = 1; // 같은 내용 연속 복사 카운트
    public bool Pinned { get; set; }
    public string? Tags { get; set; }          // 간단히 세미콜론 구분
    public string? SourceApp { get; set; }
}
