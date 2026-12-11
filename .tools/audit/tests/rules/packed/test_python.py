import unittest

from core import python_packed_lines


class PythonPackedTest(unittest.TestCase):
    def test_each_packed_form_is_reported(self) -> None:
        sources = [
            "run(a, b, c)\n",
            "x = {1: 2}\n",
            "x = {1, 2}\n",
            "x = (1, 2)\n",
            "run([1, 2])\n",
            "def f(a, b, c):\n    pass\n",
        ]
        for source in sources:
            with self.subTest(source=source):
                self.assertEqual(python_packed_lines(source), [1])

    def test_unfolded_and_small_forms_pass(self) -> None:
        sources = [
            "run(a, b)\n",
            "run(\n    a,\n    b,\n    c,\n)\n",
            "x = [1]\n",
            "a, b = c\n",
            "def f(self, a, b):\n    pass\n",
            "def f(\n    a,\n    b,\n    c,\n):\n    pass\n",
            "x: dict[str, int] = {}\n",
        ]
        for source in sources:
            with self.subTest(source=source):
                self.assertEqual(python_packed_lines(source), [])
