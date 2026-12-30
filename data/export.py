import csv
import difflib
import json
import os

CSV_FOLDER = "data/csv"
OLD_FILE = "data/translations_old.json"
OUTPUT_FILE = "data/translations.json"
OUTPUT_FILE2 = "c:\\Program Files (x86)\\Steam\\steamapps\\common\\Probably Stolen\\Mods\\ProbablyBetterSC\\beta-branch\\data\\translations.json"
LOG_FILE = "data/changelogs/1.0.2.2.1.txt"

with open(OLD_FILE, "r", encoding="utf-8") as file:
    old_dump = json.load(file)

result = {}

added = "新增翻译/Added Translations: \n"
modified = "翻译修改/Modified Translations: \n"
modified_last_ver = "基于本模组的翻译修改/Modified Translations (Within this Mod): \n"

def get_diff(old, new) -> str:
    diff = difflib.ndiff(old, new)
    diff_string = ""

    added = ""
    subtracted = ""

    for item in diff:
        if item.startswith("+ "):
            added += item[2:]
        elif item.startswith("- "):
            subtracted += item[2:]
        else:
            if added == "" and subtracted == "":
                continue
            elif added == "":
                diff_string += f"-{subtracted} "
            elif subtracted == "":
                diff_string += f"+{added} "
            else:
                diff_string += f"{subtracted}->{added} "
            added = ""
            subtracted = ""

    if added == "" and subtracted == "":
        diff_string = diff_string
    elif added == "":
        diff_string += f"-{subtracted} "
    elif subtracted == "":
        diff_string += f"+{added} "
    else:
        diff_string += f"{subtracted}->{added} "

    return diff_string


# Read every CSV file in the folder
for filename in os.listdir(CSV_FOLDER):

    if not filename.lower().endswith(".csv"):
        continue

    file_path = os.path.join(CSV_FOLDER, filename)

    # Use filename (without extension) as table name
    table_name = os.path.splitext(filename)[0]

    result[table_name] = {}

    with open(file_path, "r", encoding="utf-8-sig", newline="") as f:
        reader = csv.DictReader(f)

        for row in reader:
            m_key = (row.get("m_Key") or "").strip()
            zh = (row.get("zh") or "").strip().replace("\\n", "\n")
            zh_new = (row.get("zh_new") or "").strip().replace("\\n", "\n")

            # Skip empty keys or translations
            if not m_key or not zh_new:
                if table_name in old_dump and m_key in old_dump[table_name]:
                    modified_last_ver += f"Removed: [{table_name}|{m_key}] -> {old_dump[table_name][m_key]}\n"
                continue

            result[table_name][m_key] = zh_new
            
            if table_name not in old_dump or m_key not in old_dump[table_name]:
                if zh == "":
                    added += f"[{table_name}|{m_key}] {zh_new}\n"
                else:
                    modified += f"[{table_name}|{m_key}] {get_diff(zh, zh_new)}\n"
            elif old_dump[table_name][m_key] != zh_new:
                modified_last_ver += f"[{table_name}|{m_key}] {get_diff(old_dump[table_name][m_key], zh_new)}\n"

# Write combined JSON
with open(OUTPUT_FILE, "w", encoding="utf-8") as f:
    json.dump(result, f, ensure_ascii=False, indent=2)

with open(OUTPUT_FILE2, "w", encoding="utf-8") as f:
    json.dump(result, f, ensure_ascii=False, indent=2)

with open(OUTPUT_FILE2, "w", encoding="utf-8") as f:
    json.dump(result, f, ensure_ascii=False, indent=2)

with open(LOG_FILE, "w", encoding="utf-8") as f:
    f.write(added + "\n" + modified + "\n" + modified_last_ver)

total = sum(len(entries) for entries in result.values())

print(f"Finished! Exported {total} translations.")
print(f"Saved to: {OUTPUT_FILE}")
