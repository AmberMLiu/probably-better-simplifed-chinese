import os
import re
import json

dump = {}
for fileName in os.listdir("data/dump"):
    with open("data/dump/" + fileName, "r", encoding="utf-8") as file:
        js = json.load(file)

    if re.fullmatch(".*Shared Data.*", fileName):
        tableName = js["m_TableCollectionName"]
        dump[tableName] = {}

        for arr in js["m_Entries"]["Array"]:
            dump[tableName][arr["m_Id"]] = {
                "m_Key": arr["m_Key"],
                "en": None,
                "zh": None,
                "zh_new": None
            }

    elif re.fullmatch("(.*)_(\w\w).*", fileName):
        match = re.fullmatch("(.*)_(\w\w).*", fileName)
        tableName = match.group(1)
        lang = match.group(2)

        for arr in js["m_TableData"]["Array"]:
             dump[tableName][arr["m_Id"]][lang] = arr["m_Localized"]

        

with open("data/dump.json", "w", encoding="utf-8") as file:
    json.dump(dump, file, indent=2, ensure_ascii=False)