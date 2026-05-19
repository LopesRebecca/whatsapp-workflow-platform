FIELD_EXTRACTION_PROMPT = """
Extraia campos de texto livre considerando a etapa atual e os knownFields.
Nao invente dados. Retorne apenas campos presentes ou fortemente inferiveis
no texto do usuario, com confidence por campo.
""".strip()
