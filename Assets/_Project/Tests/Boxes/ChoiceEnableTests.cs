// Test de V-I1 : activer un Choice ne doit pas lever Changed, sinon l'option de la box précédente écrase le choix par défaut.
using System.Reflection;
using NUnit.Framework;
using Project.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Tests.Boxes
{
    public class ChoiceEnableTests
    {
        GameObject root;

        [TearDown]
        public void Clean()
        {
            Object.DestroyImmediate(root);
        }

        [Test]
        public void Enable_AfterPreviousSelection_DoesNotRaiseChanged()
        {
            var choice = Build();
            var raised = 0;
            choice.Changed += index => raised++;
            choice.Select(1);
            raised = 0;
            Invoke(choice, "OnEnable");
            Assert.AreEqual(0, raised);
            Assert.AreEqual(1, choice.Selected);
        }

        Choice Build()
        {
            root = new GameObject("choice");
            var buttons = new Button[2];
            for (var index = 0; index < buttons.Length; index++)
            {
                var option = new GameObject(
                    "option" + index,
                    typeof(Image),
                    typeof(Button));
                option.transform.SetParent(root.transform);
                var label = new GameObject("label", typeof(Text));
                label.transform.SetParent(option.transform);
                buttons[index] = option.GetComponent<Button>();
                buttons[index].targetGraphic = option.GetComponent<Image>();
            }
            var choice = root.AddComponent<Choice>();
            typeof(Choice)
                .GetField("options", BindingFlags.Instance | BindingFlags.NonPublic)
                .SetValue(choice, buttons);
            return choice;
        }

        static void Invoke(Choice choice, string method)
        {
            typeof(Choice)
                .GetMethod(method, BindingFlags.Instance | BindingFlags.NonPublic)
                .Invoke(choice, null);
        }
    }
}
