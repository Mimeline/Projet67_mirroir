# packed

Définitions tassées : les formes du C# (blocs, signatures suivies de `=>`) et le Python de l'outil.

- `test_csharp_forms.py` : un test par forme ; les formes relevées seulement ne font pas échouer l'audit, `--tassees` les liste.
- `test_python.py` : le contrôle `ast` du Python, prouvé sur du code fictif tassé.
