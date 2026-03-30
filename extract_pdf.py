import pypdf
import sys

pdf_path = r"E:\Daniel\DanielProjects\RagFlowCli\RAGFlowApi.pdf"

try:
    reader = pypdf.PdfReader(pdf_path)
    text = ""
    for i, page in enumerate(reader.pages):
        text += f"=== Page {i + 1} ===\n"
        text += page.extract_text() or "[无法提取文本，可能是扫描版或图片]"
        text += "\n\n"

    # 保存到文件
    with open(
        r"E:\Daniel\DanielProjects\RagFlowCli\RAGFlowApi-extracted.txt",
        "w",
        encoding="utf-8",
    ) as f:
        f.write(text)

    print(f"成功提取 {len(reader.pages)} 页")
    print("内容已保存到 RAGFlowApi-extracted.txt")
    print("\n=== 前 2000 字符预览 ===")
    print(text[:2000])
except Exception as e:
    print(f"错误：{e}")
    sys.exit(1)
