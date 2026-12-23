
import json
import csv
import os

with open("data/dump.json", "r", encoding="utf-8") as f:
    js = json.load(f)

for tableName in js:
    data = js[tableName]
    existing_rows = []
    existing_entries = []
    fileName = "data/csv/" + tableName + ".csv"
    if os.path.exists(fileName) and os.path.getsize(fileName) > 0:
        with open(fileName, "r", encoding="utf-8-sig", newline="") as f:
            reader = csv.DictReader(f)

            for row in reader:
                m_key = row.get("m_Key", "")
                en = row.get("en", "")
                zh = row.get("zh", "") or ""
                zh_new = row.get("zh_new") or ""

                existing_rows.append([m_key, en, zh, zh_new])
                existing_entries.append(m_key)

    # Find new entries
    new_entries = []

    modified_entries = []
    for entry_id, entry in data.items():
        m_key = entry.get("m_Key", "")
        en = entry.get("en", "")
        zh = entry.get("zh", "") or ""

        if m_key not in existing_entries:
            new_entries.append([m_key, en, zh, ""])
            existing_entries.append(m_key)
        else:
            modified = False
            i = existing_entries.index(m_key)
            entry = existing_rows[i]
            old_en = entry[1]
            old_zh = entry[2]
            old_zh_new = entry[3]

            if entry[1] != en:
                entry[1] = en
                modified = True
            
            if entry[2] != zh:
                entry[2] = zh
                modified = True

            if modified:
                modified_entries.append([m_key, old_en, old_zh, old_zh_new])
                modified_entries.append([m_key, en, zh, ""])

    # Combine old and new entries
    all_rows = existing_rows + new_entries

    # Rewrite CSV
    with open(fileName, "w", encoding="utf-8-sig", newline="") as f:
        writer = csv.writer(f)

        writer.writerow(["m_Key", "en", "zh", "zh_new"])
        writer.writerows(all_rows)

    if (len(modified_entries) > 0):
        with open("data/last_modded_csv/" + tableName + ".csv", "w", encoding="utf-8-sig", newline="") as f:
            writer = csv.writer(f)
            
            writer.writerow(["m_Key", "en", "zh", "zh_new"])
            writer.writerows(modified_entries)

    print(f"[{tableName}] Existing entries preserved in: {len(existing_rows)}")
    print(f"[{tableName}] New entries added: {len(new_entries)}")
    print(f"[{tableName}] Modified entries: {(len(modified_entries) // 2)}")
    print(f"[{tableName}] Total entries: {len(all_rows)}")
