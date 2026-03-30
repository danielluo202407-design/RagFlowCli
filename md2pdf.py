"""
將 Markdown 轉換為帶有書簽的 PDF
使用：python md2pdf.py README.md output.pdf
"""

import markdown
from reportlab.lib import colors
from reportlab.lib.pagesizes import A4
from reportlab.lib.styles import getSampleStyleSheet, ParagraphStyle
from reportlab.lib.units import inch, cm
from reportlab.platypus import (
    SimpleDocTemplate,
    Paragraph,
    Spacer,
    PageBreak,
    Table,
    TableStyle,
    KeepTogether,
)
from reportlab.lib.enums import TA_LEFT, TA_CENTER
from reportlab.pdfbase import pdfmetrics
from reportlab.pdfbase.ttfonts import TTFont
from reportlab.lib.colors import HexColor
import re
import sys
import os

# 註冊中文字體
chinese_font_name = "STSong"  # 默認使用 Acrobat 自帶中文字體
try:
    # 嘗試使用微軟正黑體
    font_path = r"C:\Windows\Fonts\msjh.ttf"
    if os.path.exists(font_path):
        pdfmetrics.registerFont(TTFont("MicrosoftJhengHei", font_path))
        pdfmetrics.registerFont(
            TTFont("MicrosoftJhengHei-Bold", r"C:\Windows\Fonts\msjhbd.ttf")
        )
        chinese_font_name = "MicrosoftJhengHei"
        print("[OK] 已註冊微軟正黑體")
    else:
        # 嘗試其他中文字體
        font_candidates = [
            r"C:\Windows\Fonts\simsun.ttc",  # 宋體
            r"C:\Windows\Fonts\simhei.ttf",  # 黑體
        ]
        for font_path in font_candidates:
            if os.path.exists(font_path):
                pdfmetrics.registerFont(TTFont("Chinese", font_path))
                pdfmetrics.registerFont(TTFont("Chinese-Bold", font_path))
                chinese_font_name = "Chinese"
                print(f"[OK] 已註冊字體：{font_path}")
                break
except Exception as e:
    print(f"[WARN] 字體註冊警告：{e}")


def parse_markdown_headings(md_content):
    """解析 Markdown 標題並返回書簽結構"""
    bookmarks = []
    lines = md_content.split("\n")
    for line in lines:
        match = re.match(r"^(#{1,6})\s+(.+)$", line)
        if match:
            level = len(match.group(1))
            title = match.group(2).strip()
            # 清除 emoji 和格式
            title = re.sub(r"[^\w\s\u4e00-\u9fff\-\(\)\.\,\：]", "", title)
            bookmarks.append((level, title))
    return bookmarks


def convert_markdown_to_pdf(md_file, pdf_file):
    """將 Markdown 文件轉換為 PDF"""

    # 讀取 Markdown 文件
    with open(md_file, "r", encoding="utf-8") as f:
        md_content = f.read()

    # 解析標題以創建書簽
    bookmarks = parse_markdown_headings(md_content)

    # 創建 PDF 文檔
    doc = SimpleDocTemplate(
        pdf_file,
        pagesize=A4,
        rightMargin=2 * cm,
        leftMargin=2 * cm,
        topMargin=2 * cm,
        bottomMargin=2 * cm,
        title="RAGFlow CLI 使用手冊",
        author="RagFlowCli Team",
    )

    # 定義樣式
    styles = getSampleStyleSheet()

    # 註冊中文字體樣式
    chinese_font_name = (
        "MicrosoftJhengHei"
        if "MicrosoftJhengHei" in [f[0] for f in pdfmetrics.getRegisteredFontNames()]
        else "Chinese"
    )

    styles.add(
        ParagraphStyle(
            name="ChineseTitle",
            parent=styles["Title"],
            fontName=f"{chinese_font_name}-Bold",
            fontSize=24,
            spaceAfter=30,
            alignment=TA_CENTER,
            leading=32,
        )
    )

    styles.add(
        ParagraphStyle(
            name="ChineseHeading1",
            parent=styles["Heading1"],
            fontName=f"{chinese_font_name}-Bold",
            fontSize=18,
            spaceAfter=12,
            spaceBefore=20,
            leading=24,
        )
    )

    styles.add(
        ParagraphStyle(
            name="ChineseHeading2",
            parent=styles["Heading2"],
            fontName=f"{chinese_font_name}-Bold",
            fontSize=14,
            spaceAfter=10,
            spaceBefore=16,
            leading=18,
        )
    )

    styles.add(
        ParagraphStyle(
            name="ChineseHeading3",
            parent=styles["Heading3"],
            fontName=f"{chinese_font_name}-Bold",
            fontSize=12,
            spaceAfter=8,
            spaceBefore=12,
            leading=15,
        )
    )

    styles.add(
        ParagraphStyle(
            name="ChineseBody",
            parent=styles["Normal"],
            fontName=chinese_font_name,
            fontSize=10,
            spaceAfter=6,
            leading=14,
        )
    )

    styles.add(
        ParagraphStyle(
            name="ChineseCode",
            parent=styles["Code"],
            fontName="Courier",
            fontSize=9,
            spaceAfter=8,
            spaceBefore=8,
            leading=12,
            backColor=HexColor("#f5f5f5"),
            borderColor=HexColor("#dddddd"),
            borderWidth=1,
            padding=5,
        )
    )

    # 構建 PDF 內容
    story = []

    # 標題
    story.append(Paragraph("RAGFlow CLI 使用手冊", styles["ChineseTitle"]))
    story.append(Spacer(1, 0.3 * inch))
    story.append(Paragraph("版本 v2.4.0 | 2026-03-29", styles["ChineseBody"]))
    story.append(Spacer(1, 0.2 * inch))
    story.append(PageBreak())

    # 目錄
    story.append(Paragraph("目錄", styles["ChineseHeading1"]))
    story.append(Spacer(1, 12))

    # 生成目錄
    toc_style = TableStyle(
        [
            ("LEFTPADDING", (0, 0), (-1, -1), 0),
            ("RIGHTPADDING", (0, 0), (-1, -1), 0),
            ("TOPPADDING", (0, 0), (-1, -1), 2),
            ("BOTTOMPADDING", (0, 0), (-1, -1), 2),
            ("VALIGN", (0, 0), (-1, -1), "TOP"),
        ]
    )

    toc_data = []
    for level, title in bookmarks:
        if level <= 3:  # 只顯示前 3 級標題
            indent = "  " * (level - 1)
            toc_data.append([f"{indent}• {title}"])

    if toc_data:
        toc_table = Table(toc_data, colWidths=[6.5 * inch])
        toc_table.setStyle(toc_style)
        story.append(toc_table)

    story.append(PageBreak())

    # 處理 Markdown 內容
    md = markdown.Markdown(extensions=["tables", "fenced_code", "toc"])
    html = md.convert(md_content)

    # 解析 HTML 並添加到 story
    # 這裡簡化處理，實際使用中可以更複雜
    lines = md_content.split("\n")
    current_paragraph = []
    in_code_block = False
    code_lines = []

    for line in lines:
        # 跳過標題（已經在目錄中處理）
        if re.match(r"^#{1,6}\s+", line):
            if current_paragraph:
                story.append(
                    Paragraph(" ".join(current_paragraph), styles["ChineseBody"])
                )
                current_paragraph = []

            # 添加標題
            heading_match = re.match(r"^(#{1,6})\s+(.+)$", line)
            if heading_match:
                level = len(heading_match.group(1))
                title = heading_match.group(2)
                if level == 1:
                    story.append(Paragraph(title, styles["ChineseHeading1"]))
                elif level == 2:
                    story.append(Paragraph(title, styles["ChineseHeading2"]))
                elif level == 3:
                    story.append(Paragraph(title, styles["ChineseHeading3"]))
            continue

        # 處理代碼塊
        if line.startswith("```"):
            if in_code_block:
                # 結束代碼塊
                in_code_block = False
                code_text = "\n".join(code_lines)
                # 簡化：將代碼作為普通段落
                story.append(
                    Paragraph(
                        code_text[:500] + "..." if len(code_text) > 500 else code_text,
                        styles["ChineseCode"],
                    )
                )
                code_lines = []
            else:
                # 開始代碼塊
                in_code_block = True
            continue

        if in_code_block:
            code_lines.append(line)
            continue

        # 處理空行
        if not line.strip():
            if current_paragraph:
                story.append(
                    Paragraph(" ".join(current_paragraph), styles["ChineseBody"])
                )
                current_paragraph = []
            story.append(Spacer(1, 6))
            continue

        # 收集段落
        current_paragraph.append(line)

    # 添加剩餘段落
    if current_paragraph:
        story.append(Paragraph(" ".join(current_paragraph), styles["ChineseBody"]))

    # 構建 PDF
    doc.build(story)
    print(f"[OK] PDF 已生成：{pdf_file}")


if __name__ == "__main__":
    if len(sys.argv) < 3:
        print("使用：python md2pdf.py <input.md> <output.pdf>")
        sys.exit(1)

    md_file = sys.argv[1]
    pdf_file = sys.argv[2]

    if not os.path.exists(md_file):
        print(f"錯誤：文件不存在：{md_file}")
        sys.exit(1)

    convert_markdown_to_pdf(md_file, pdf_file)
