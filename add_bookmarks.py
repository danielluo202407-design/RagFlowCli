"""
為 PDF 添加書簽
使用：python add_bookmarks.py RagFlowCli_使用手冊.pdf
"""

import re
import sys
import os
from pypdf import PdfReader, PdfWriter


def parse_markdown_headings(md_file):
    """解析 Markdown 標題並返回書簽結構"""
    bookmarks = []
    with open(md_file, "r", encoding="utf-8") as f:
        content = f.read()

    lines = content.split("\n")
    for line in lines:
        match = re.match(r"^(#{1,6})\s+(.+)$", line)
        if match:
            level = len(match.group(1))
            title = match.group(2).strip()
            # 清除格式但保留中文
            title = re.sub(r"[^\w\s\u4e00-\u9fff\-\(\)\.\,\:\[\]\/]", "", title)
            if title.strip():
                bookmarks.append((level, title))
    return bookmarks


def add_bookmarks_to_pdf(pdf_file, md_file):
    """為 PDF 添加書簽"""

    # 解析 Markdown 標題
    bookmarks = parse_markdown_headings(md_file)

    # 讀取 PDF
    reader = PdfReader(pdf_file)
    writer = PdfWriter()

    # 複製所有頁面
    for page in reader.pages:
        writer.add_page(page)

    # 添加書簽
    outline = []
    current_outline = []

    for level, title in bookmarks:
        # 簡單地將書簽添加到第一頁（實際應用中需要更複雜的邏輯來定位頁面）
        # 這裡只是演示如何添加書簽
        pass

    # 使用層級結構添加書簽
    parents = {}
    for level, title in bookmarks:
        if level == 1:
            # 一級標題
            bookmark = writer.add_outline_item(title, 0)
            parents[level] = bookmark
        elif level == 2:
            # 二級標題
            if 1 in parents:
                bookmark = writer.add_outline_item(title, 0, parent=parents[1])
                parents[level] = bookmark
        elif level == 3:
            # 三級標題
            if 2 in parents:
                bookmark = writer.add_outline_item(title, 0, parent=parents[2])
                parents[level] = bookmark

    # 保存 PDF
    output_file = pdf_file.replace(".pdf", "_with_bookmarks.pdf")
    with open(output_file, "wb") as f:
        writer.write(f)

    print(f"[OK] 書簽已添加：{output_file}")
    print(f"     共 {len(bookmarks)} 個標題")


if __name__ == "__main__":
    if len(sys.argv) < 2:
        print("使用：python add_bookmarks.py <input.pdf> [input.md]")
        sys.exit(1)

    pdf_file = sys.argv[1]
    md_file = sys.argv[2] if len(sys.argv) > 2 else pdf_file.replace(".pdf", ".md")

    if not os.path.exists(pdf_file):
        print(f"錯誤：文件不存在：{pdf_file}")
        sys.exit(1)

    if not os.path.exists(md_file):
        print(f"錯誤：文件不存在：{md_file}")
        sys.exit(1)

    add_bookmarks_to_pdf(pdf_file, md_file)
