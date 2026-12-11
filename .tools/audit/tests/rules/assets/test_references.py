from core import check_references
from tests import FakeProject

SCRIPT = (
    "using UnityEngine;\n"
    "class Slot : MonoBehaviour\n"
    "{\n"
    "    [SerializeField] Spinner loading;\n"
    "    [SerializeField] GameObject error;\n"
    "    [SerializeField] Text[] labels;\n"
    "    [SerializeField] int slotNumber = 1;\n"
    "}\n"
)
META = "fileFormatVersion: 2\nguid: cb2e8ae7d7184c2f9a9e34bf7ac358a5\n"


def prefab(
    loading: int,
    error: int = 100,
    labels: int = 200,
) -> str:
    return (
        "%YAML 1.1\n"
        "--- !u!1 &100\nGameObject:\n  m_Name: Error\n"
        "--- !u!114 &200\nMonoBehaviour:\n  m_Name: Label\n"
        "--- !u!114 &300\nMonoBehaviour:\n"
        "  m_Script: {fileID: 11500000, guid: cb2e8ae7d7184c2f9a9e34bf7ac358a5, type: 3}\n"
        "  slotNumber: 1\n"
        f"  loading: {{fileID: {loading}}}\n"
        f"  error: {{fileID: {error}}}\n"
        "  labels:\n"
        f"  - {{fileID: {labels}}}\n"
    )


class ReferencesTest(FakeProject):
    def setUp(self) -> None:
        super().setUp()
        self.write("Runtime/Slot.cs", SCRIPT)
        self.write("Runtime/Slot.cs.meta", META)

    def test_component_field_aimed_at_a_component_passes(self) -> None:
        self.write("Content/Room.prefab", prefab(loading=200))
        self.write("Content/Null.prefab", prefab(loading=0, error=100))
        self.assertEqual(check_references(self.root), [])

    def test_component_field_aimed_at_a_game_object_fails_with_its_line(self) -> None:
        self.write("Content/Room.prefab", prefab(loading=100))
        found = check_references(self.root)
        self.assertEqual([violation.line for violation in found], [12])
        self.assertIn("champ loading de type Spinner vise un GameObject", found[0].rule)

    def test_list_item_and_scene_are_checked(self) -> None:
        self.write("Scenes/Main.unity", prefab(loading=200, labels=100))
        found = check_references(self.root)
        self.assertEqual([violation.line for violation in found], [15])
