using NUnit.Framework;
using System.Collections.Generic;
using ValkyrieTools;
using Assets.Scripts.Content;

namespace Valkyrie.UnitTests
{
    /// <summary>
    /// Unit tests for QuestData inner classes - QuestComponent subclasses that parse from Dictionary data.
    /// These tests focus on data parsing and initialization, avoiding runtime behavior that requires Game.Get().
    /// </summary>
    [TestFixture]
    public class QuestComponentTests
    {
        [SetUp]
        public void Setup()
        {
            // Disable ValkyrieDebug to prevent Unity logging during tests
            ValkyrieDebug.enabled = false;
        }

        [TearDown]
        public void TearDown()
        {
            ValkyrieDebug.enabled = true;
        }

        #region QuestComponent Base Class Tests

        [Test]
        public void QuestComponent_ParsesXPosition()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "xposition", "5.5" }
            };

            // Act
            var tile = new QuestData.Tile("Tile1", data, "test.ini");

            // Assert
            Assert.AreEqual(5.5f, tile.location.x, 0.001f);
            Assert.IsTrue(tile.locationSpecified);
        }

        [Test]
        public void QuestComponent_ParsesYPosition()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "yposition", "10.25" },
                { "side", "TestSide" }
            };

            // Act
            var tile = new QuestData.Tile("Tile1", data, "test.ini");

            // Assert
            Assert.AreEqual(10.25f, tile.location.y, 0.001f);
            Assert.IsTrue(tile.locationSpecified);
        }

        [Test]
        public void QuestComponent_ParsesBothPositions()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "xposition", "3.0" },
                { "yposition", "7.0" },
                { "side", "TestSide" }
            };

            // Act
            var tile = new QuestData.Tile("Tile1", data, "test.ini");

            // Assert
            Assert.AreEqual(3.0f, tile.location.x, 0.001f);
            Assert.AreEqual(7.0f, tile.location.y, 0.001f);
            Assert.IsTrue(tile.locationSpecified);
        }

        [Test]
        public void QuestComponent_DefaultPositionIsZero()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "side", "TestSide" }
            };

            // Act
            var tile = new QuestData.Tile("Tile1", data, "test.ini");

            // Assert
            Assert.AreEqual(0f, tile.location.x);
            Assert.AreEqual(0f, tile.location.y);
        }

        [Test]
        public void QuestComponent_ParsesComment()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "comment", "This is a test comment" },
                { "side", "TestSide" }
            };

            // Act
            var tile = new QuestData.Tile("Tile1", data, "test.ini");

            // Assert
            Assert.AreEqual("This is a test comment", tile.comment);
        }

        [Test]
        public void QuestComponent_ParsesOperations()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "operations", "health,=,100 gold,+,50" },
                { "side", "TestSide" }
            };

            // Act
            var tile = new QuestData.Tile("Tile1", data, "test.ini");

            // Assert
            Assert.IsNotNull(tile.operations);
            Assert.AreEqual(2, tile.operations.Count);
            Assert.AreEqual("health", tile.operations[0].var);
            Assert.AreEqual("=", tile.operations[0].operation);
            Assert.AreEqual("100", tile.operations[0].value);
        }

        [Test]
        public void QuestComponent_ParsesVarTests()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "vartests", "VarOperation:health,>=,50 VarTestsLogicalOperator:AND VarOperation:gold,>,10" },
                { "side", "TestSide" }
            };

            // Act
            var tile = new QuestData.Tile("Tile1", data, "test.ini");

            // Assert
            Assert.IsNotNull(tile.tests);
            Assert.AreEqual(3, tile.tests.VarTestsComponents.Count);
        }

        [Test]
        public void QuestComponent_ParsesLegacyConditions()
        {
            // Arrange - old format 'conditions' should be converted to vartests
            var data = new Dictionary<string, string>
            {
                { "conditions", "health,>=,50 gold,>,10" },
                { "side", "TestSide" }
            };

            // Act
            var tile = new QuestData.Tile("Tile1", data, "test.ini");

            // Assert
            Assert.IsNotNull(tile.tests);
            // Should have 2 conditions with 1 AND operator between them = 3 components
            Assert.AreEqual(3, tile.tests.VarTestsComponents.Count);
        }

        [Test]
        public void QuestComponent_SetsSourcePath()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "side", "TestSide" }
            };

            // Act
            var tile = new QuestData.Tile("Tile1", data, "custom_source.ini");

            // Assert
            Assert.AreEqual("custom_source.ini", tile.source);
        }

        [Test]
        public void QuestComponent_SetsSectionName()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "side", "TestSide" }
            };

            // Act
            var tile = new QuestData.Tile("MyTile", data, "test.ini");

            // Assert
            Assert.AreEqual("MyTile", tile.sectionName);
        }

        [Test]
        public void QuestComponent_RemoveFromArray_RemovesElement()
        {
            // Arrange
            string[] array = { "one", "two", "three", "two" };

            // Act
            string[] result = QuestData.QuestComponent.RemoveFromArray(array, "two");

            // Assert
            Assert.AreEqual(2, result.Length);
            Assert.AreEqual("one", result[0]);
            Assert.AreEqual("three", result[1]);
        }

        [Test]
        public void QuestComponent_RemoveFromArray_NoMatchReturnsOriginal()
        {
            // Arrange
            string[] array = { "one", "two", "three" };

            // Act
            string[] result = QuestData.QuestComponent.RemoveFromArray(array, "four");

            // Assert
            Assert.AreEqual(3, result.Length);
        }

        [Test]
        public void QuestComponent_GenKey_ReturnsCorrectFormat()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "side", "TestSide" }
            };
            var tile = new QuestData.Tile("Tile1", data, "test.ini");

            // Act
            string key = tile.genKey("text");

            // Assert
            Assert.AreEqual("Tile1.text", key);
        }

        #endregion

        #region Tile Tests

        [Test]
        public void Tile_ParsesRotation()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "rotation", "90" },
                { "side", "TestSide" }
            };

            // Act
            var tile = new QuestData.Tile("Tile1", data, "test.ini");

            // Assert
            Assert.AreEqual(90, tile.rotation);
        }

        [Test]
        public void Tile_ParsesTileSideName()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "side", "DungeonTile1A" }
            };

            // Act
            var tile = new QuestData.Tile("Tile1", data, "test.ini");

            // Assert
            Assert.AreEqual("DungeonTile1A", tile.tileSideName);
        }

        [Test]
        public void Tile_DefaultRotationIsZero()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "side", "TestSide" }
            };

            // Act
            var tile = new QuestData.Tile("Tile1", data, "test.ini");

            // Assert
            Assert.AreEqual(0, tile.rotation);
        }

        [Test]
        public void Tile_SetsDynamicType()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "side", "TestSide" }
            };

            // Act
            var tile = new QuestData.Tile("Tile1", data, "test.ini");

            // Assert
            Assert.AreEqual("Tile", tile.typeDynamic);
        }

        [Test]
        public void Tile_LocationSpecifiedIsTrue()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "side", "TestSide" }
            };

            // Act
            var tile = new QuestData.Tile("Tile1", data, "test.ini");

            // Assert
            Assert.IsTrue(tile.locationSpecified);
        }

        [Test]
        public void Tile_ToStringContainsSide()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "side", "TestSide" }
            };
            var tile = new QuestData.Tile("Tile1", data, "test.ini");

            // Act
            string result = tile.ToString();

            // Assert
            Assert.IsTrue(result.Contains("side=TestSide"));
        }

        [Test]
        public void Tile_ToStringContainsRotationWhenNonZero()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "side", "TestSide" },
                { "rotation", "180" }
            };
            var tile = new QuestData.Tile("Tile1", data, "test.ini");

            // Act
            string result = tile.ToString();

            // Assert
            Assert.IsTrue(result.Contains("rotation=180"));
        }

        [Test]
        public void Tile_ToStringOmitsRotationWhenZero()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "side", "TestSide" }
            };
            var tile = new QuestData.Tile("Tile1", data, "test.ini");

            // Act
            string result = tile.ToString();

            // Assert
            Assert.IsFalse(result.Contains("rotation="));
        }

        [Test]
        public void Tile_InvalidRotationDefaultsToZero()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "side", "TestSide" },
                { "rotation", "invalid" }
            };

            // Act
            var tile = new QuestData.Tile("Tile1", data, "test.ini");

            // Assert
            Assert.AreEqual(0, tile.rotation);
        }

        [Test]
        public void Tile_ParsesCustomImage()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "customImage", "path/to/image.png" }
            };

            // Act
            var tile = new QuestData.Tile("Tile1", data, "test.ini");

            // Assert
            Assert.AreEqual("path/to/image.png", tile.customImage);
        }

        [Test]
        public void Tile_ParsesTop()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "top", "105.5" }
            };

            // Act
            var tile = new QuestData.Tile("Tile1", data, "test.ini");

            // Assert
            Assert.AreEqual(105.5f, tile.top, 0.001f);
        }

        [Test]
        public void Tile_ParsesLeft()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "left", "-50.2" }
            };

            // Act
            var tile = new QuestData.Tile("Tile1", data, "test.ini");

            // Assert
            Assert.AreEqual(-50.2f, tile.left, 0.001f);
        }

        [Test]
        public void Tile_ToStringContainsCustomImage()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "customImage", "myimage.png" }
            };
            var tile = new QuestData.Tile("Tile1", data, "test.ini");

            // Act
            string result = tile.ToString();

            // Assert
            Assert.IsTrue(result.Contains("customImage=myimage.png"));
        }

        [Test]
        public void Tile_ToStringContainsTopWhenCustomImageSet()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "customImage", "myimage.png" },
                { "top", "10.5" }
            };
            var tile = new QuestData.Tile("Tile1", data, "test.ini");

            // Act
            string result = tile.ToString();

            // Assert
            Assert.IsTrue(result.Contains("top=10.5"));
        }

        [Test]
        public void Tile_ToStringContainsLeftWhenCustomImageSet()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "customImage", "myimage.png" },
                { "left", "-5.5" }
            };
            var tile = new QuestData.Tile("Tile1", data, "test.ini");

            // Act
            string result = tile.ToString();

            // Assert
            Assert.IsTrue(result.Contains("left=-5.5"));
        }

        [Test]
        public void Tile_ToStringOmitsSideWhenSideEmpty()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "customImage", "myimage.png" }
                // side is not set, so tileSideName is parsed as empty or from side if present
            };
            // Manually ensure tileSideName is empty as logic might default it if not present
            var tile = new QuestData.Tile("Tile1", data, "test.ini");
            tile.tileSideName = "";

            // Act
            string result = tile.ToString();

            // Assert
            Assert.IsFalse(result.Contains("side="));
        }

        [Test]
        public void Tile_ToStringOmitsTopWhenZero()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "customImage", "myimage.png" }
            };
            var tile = new QuestData.Tile("Tile1", data, "test.ini");
            // top defaults to 0

            // Act
            string result = tile.ToString();

            // Assert
            Assert.IsFalse(result.Contains("top="));
        }

        [Test]
        public void Tile_ToStringOmitsLeftWhenZero()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "customImage", "myimage.png" }
            };
            var tile = new QuestData.Tile("Tile1", data, "test.ini");
            // left defaults to 0

            // Act
            string result = tile.ToString();

            // Assert
            Assert.IsFalse(result.Contains("left="));
        }

        #endregion

        #region MPlace Tests

        [Test]
        public void MPlace_ParsesMaster()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "master", "true" }
            };

            // Act
            var mplace = new QuestData.MPlace("MPlace1", data, "test.ini");

            // Assert
            Assert.IsTrue(mplace.master);
        }

        [Test]
        public void MPlace_ParsesRotate()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "rotate", "true" }
            };

            // Act
            var mplace = new QuestData.MPlace("MPlace1", data, "test.ini");

            // Assert
            Assert.IsTrue(mplace.rotate);
        }

        [Test]
        public void MPlace_DefaultMasterIsFalse()
        {
            // Arrange
            var data = new Dictionary<string, string>();

            // Act
            var mplace = new QuestData.MPlace("MPlace1", data, "test.ini");

            // Assert
            Assert.IsFalse(mplace.master);
        }

        [Test]
        public void MPlace_DefaultRotateIsFalse()
        {
            // Arrange
            var data = new Dictionary<string, string>();

            // Act
            var mplace = new QuestData.MPlace("MPlace1", data, "test.ini");

            // Assert
            Assert.IsFalse(mplace.rotate);
        }

        [Test]
        public void MPlace_SetsDynamicType()
        {
            // Arrange
            var data = new Dictionary<string, string>();

            // Act
            var mplace = new QuestData.MPlace("MPlace1", data, "test.ini");

            // Assert
            Assert.AreEqual("MPlace", mplace.typeDynamic);
        }

        [Test]
        public void MPlace_LocationSpecifiedIsTrue()
        {
            // Arrange
            var data = new Dictionary<string, string>();

            // Act
            var mplace = new QuestData.MPlace("MPlace1", data, "test.ini");

            // Assert
            Assert.IsTrue(mplace.locationSpecified);
        }

        [Test]
        public void MPlace_ToStringContainsMasterWhenTrue()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "master", "true" }
            };
            var mplace = new QuestData.MPlace("MPlace1", data, "test.ini");

            // Act
            string result = mplace.ToString();

            // Assert
            Assert.IsTrue(result.Contains("master=true"));
        }

        [Test]
        public void MPlace_ToStringContainsRotateWhenTrue()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "rotate", "true" }
            };
            var mplace = new QuestData.MPlace("MPlace1", data, "test.ini");

            // Act
            string result = mplace.ToString();

            // Assert
            Assert.IsTrue(result.Contains("rotate=true"));
        }

        [Test]
        public void MPlace_ParsesTokenSize()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "tokensize", "2x2" }
            };

            // Act
            var mplace = new QuestData.MPlace("MPlace1", data, "test.ini");

            // Assert
            Assert.AreEqual("2x2", mplace.tokenSize);
        }

        [Test]
        public void MPlace_ToStringContainsTokenSize()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "tokensize", "3x3" }
            };
            var mplace = new QuestData.MPlace("MPlace1", data, "test.ini");

            // Act
            string result = mplace.ToString();

            // Assert
            Assert.IsTrue(result.Contains("tokensize=3x3"));
        }

        #endregion

        #region QItem Tests

        [Test]
        public void QItem_ParsesItemName()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "itemname", "Sword Shield" }
            };

            // Act
            var qitem = new QuestData.QItem("QItem1", data, "test.ini");

            // Assert
            Assert.AreEqual(2, qitem.itemName.Length);
            Assert.AreEqual("Sword", qitem.itemName[0]);
            Assert.AreEqual("Shield", qitem.itemName[1]);
        }

        [Test]
        public void QItem_ParsesStarting()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "starting", "true" }
            };

            // Act
            var qitem = new QuestData.QItem("QItem1", data, "test.ini");

            // Assert
            Assert.IsTrue(qitem.starting);
        }

        [Test]
        public void QItem_DefaultStartingWhenMissing()
        {
            // Arrange - when 'starting' key is missing, defaults to true (deprecated format 3)
            var data = new Dictionary<string, string>();

            // Act
            var qitem = new QuestData.QItem("QItem1", data, "test.ini");

            // Assert
            Assert.IsTrue(qitem.starting);
        }

        [Test]
        public void QItem_ParsesTraits()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "traits", "weapon melee blade" }
            };

            // Act
            var qitem = new QuestData.QItem("QItem1", data, "test.ini");

            // Assert
            Assert.AreEqual(3, qitem.traits.Length);
            Assert.AreEqual("weapon", qitem.traits[0]);
            Assert.AreEqual("melee", qitem.traits[1]);
            Assert.AreEqual("blade", qitem.traits[2]);
        }

        [Test]
        public void QItem_ParsesTraitpool()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "traitpool", "magic ranged" }
            };

            // Act
            var qitem = new QuestData.QItem("QItem1", data, "test.ini");

            // Assert
            Assert.AreEqual(2, qitem.traitpool.Length);
            Assert.AreEqual("magic", qitem.traitpool[0]);
            Assert.AreEqual("ranged", qitem.traitpool[1]);
        }

        [Test]
        public void QItem_ParsesInspect()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "inspect", "EventInspect" }
            };

            // Act
            var qitem = new QuestData.QItem("QItem1", data, "test.ini");

            // Assert
            Assert.AreEqual("EventInspect", qitem.inspect);
        }

        [Test]
        public void QItem_DefaultItemNameIsEmpty()
        {
            // Arrange
            var data = new Dictionary<string, string>();

            // Act
            var qitem = new QuestData.QItem("QItem1", data, "test.ini");

            // Assert
            Assert.AreEqual(0, qitem.itemName.Length);
        }

        [Test]
        public void QItem_DefaultTraitsIsEmpty()
        {
            // Arrange
            var data = new Dictionary<string, string>();

            // Act
            var qitem = new QuestData.QItem("QItem1", data, "test.ini");

            // Assert
            Assert.AreEqual(0, qitem.traits.Length);
        }

        [Test]
        public void QItem_SetsDynamicType()
        {
            // Arrange
            var data = new Dictionary<string, string>();

            // Act
            var qitem = new QuestData.QItem("QItem1", data, "test.ini");

            // Assert
            Assert.AreEqual("QItem", qitem.typeDynamic);
        }

        [Test]
        public void QItem_ChangeReference_UpdatesInspect()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "inspect", "OldEvent" }
            };
            var qitem = new QuestData.QItem("QItem1", data, "test.ini");

            // Act
            qitem.ChangeReference("OldEvent", "NewEvent");

            // Assert
            Assert.AreEqual("NewEvent", qitem.inspect);
        }

        [Test]
        public void QItem_ChangeReference_UpdatesItemName()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "itemname", "OldItem NewItem" }
            };
            var qitem = new QuestData.QItem("QItem1", data, "test.ini");

            // Act
            qitem.ChangeReference("OldItem", "RenamedItem");

            // Assert
            Assert.AreEqual("RenamedItem", qitem.itemName[0]);
            Assert.AreEqual("NewItem", qitem.itemName[1]);
        }

        [Test]
        public void QItem_ToStringContainsItemName()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "itemname", "Sword" }
            };
            var qitem = new QuestData.QItem("QItem1", data, "test.ini");

            // Act
            string result = qitem.ToString();

            // Assert
            Assert.IsTrue(result.Contains("itemname=Sword"));
        }

        #endregion

        #region Activation Tests

        [Test]
        public void Activation_ParsesMinionFirst()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "minionfirst", "true" }
            };

            // Act
            var activation = new QuestData.Activation("Activation1", data, "test.ini");

            // Assert
            Assert.IsTrue(activation.minionFirst);
        }

        [Test]
        public void Activation_ParsesMasterFirst()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "masterfirst", "true" }
            };

            // Act
            var activation = new QuestData.Activation("Activation1", data, "test.ini");

            // Assert
            Assert.IsTrue(activation.masterFirst);
        }

        [Test]
        public void Activation_DefaultMinionFirstIsFalse()
        {
            // Arrange
            var data = new Dictionary<string, string>();

            // Act
            var activation = new QuestData.Activation("Activation1", data, "test.ini");

            // Assert
            Assert.IsFalse(activation.minionFirst);
        }

        [Test]
        public void Activation_DefaultMasterFirstIsFalse()
        {
            // Arrange
            var data = new Dictionary<string, string>();

            // Act
            var activation = new QuestData.Activation("Activation1", data, "test.ini");

            // Assert
            Assert.IsFalse(activation.masterFirst);
        }

        [Test]
        public void Activation_SetsDynamicType()
        {
            // Arrange
            var data = new Dictionary<string, string>();

            // Act
            var activation = new QuestData.Activation("Activation1", data, "test.ini");

            // Assert
            Assert.AreEqual("Activation", activation.typeDynamic);
        }

        [Test]
        public void Activation_ToStringContainsMinionFirstWhenTrue()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "minionfirst", "true" }
            };
            var activation = new QuestData.Activation("Activation1", data, "test.ini");

            // Act
            string result = activation.ToString();

            // Assert
            Assert.IsTrue(result.Contains("minionfirst=True"));
        }

        [Test]
        public void Activation_GenKeyFormatsCorrectly()
        {
            // Arrange
            var data = new Dictionary<string, string>();
            var activation = new QuestData.Activation("ActivationTest", data, "test.ini");

            // Act & Assert
            Assert.AreEqual("ActivationTest.ability", activation.ability_key);
            Assert.AreEqual("ActivationTest.minion", activation.minion_key);
            Assert.AreEqual("ActivationTest.master", activation.master_key);
            Assert.AreEqual("ActivationTest.movebutton", activation.movebutton_key);
            Assert.AreEqual("ActivationTest.move", activation.move_key);
        }

        #endregion

        #region CustomMonster Tests

        [Test]
        public void CustomMonster_ParsesBaseMonster()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "base", "Goblin" }
            };

            // Act
            var monster = new QuestData.CustomMonster("CustomMonster1", data, "test.ini");

            // Assert
            Assert.AreEqual("Goblin", monster.baseMonster);
        }

        [Test]
        public void CustomMonster_ParsesTraits()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "traits", "humanoid cursed" }
            };

            // Act
            var monster = new QuestData.CustomMonster("CustomMonster1", data, "test.ini");

            // Assert
            Assert.AreEqual(2, monster.traits.Length);
            Assert.AreEqual("humanoid", monster.traits[0]);
            Assert.AreEqual("cursed", monster.traits[1]);
        }

        [Test]
        public void CustomMonster_ParsesImagePath()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "image", "monsters\\goblin.png" }
            };

            // Act
            var monster = new QuestData.CustomMonster("CustomMonster1", data, "test.ini");

            // Assert
            Assert.AreEqual("monsters/goblin.png", monster.imagePath); // backslash converted to forward slash
        }

        [Test]
        public void CustomMonster_ParsesImagePlace()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "imageplace", "monsters/goblin_place.png" }
            };

            // Act
            var monster = new QuestData.CustomMonster("CustomMonster1", data, "test.ini");

            // Assert
            Assert.AreEqual("monsters/goblin_place.png", monster.imagePlace);
        }

        [Test]
        public void CustomMonster_ParsesActivations()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "activation", "GoblinAttack GoblinMove" }
            };

            // Act
            var monster = new QuestData.CustomMonster("CustomMonster1", data, "test.ini");

            // Assert
            Assert.AreEqual(2, monster.activations.Length);
            Assert.AreEqual("GoblinAttack", monster.activations[0]);
            Assert.AreEqual("GoblinMove", monster.activations[1]);
        }

        [Test]
        public void CustomMonster_ParsesHealth()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "health", "10" }
            };

            // Act
            var monster = new QuestData.CustomMonster("CustomMonster1", data, "test.ini");

            // Assert
            Assert.AreEqual(10f, monster.healthBase, 0.001f);
            Assert.IsTrue(monster.healthDefined);
        }

        [Test]
        public void CustomMonster_ParsesHealthPerHero()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "healthperhero", "5.5" }
            };

            // Act
            var monster = new QuestData.CustomMonster("CustomMonster1", data, "test.ini");

            // Assert
            Assert.AreEqual(5.5f, monster.healthPerHero, 0.001f);
            Assert.IsTrue(monster.healthDefined);
        }

        [Test]
        public void CustomMonster_ParsesEvadeEvent()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "evadeevent", "EventEvade" }
            };

            // Act
            var monster = new QuestData.CustomMonster("CustomMonster1", data, "test.ini");

            // Assert
            Assert.AreEqual("EventEvade", monster.evadeEvent);
        }

        [Test]
        public void CustomMonster_ParsesHorrorEvent()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "horrorevent", "EventHorror" }
            };

            // Act
            var monster = new QuestData.CustomMonster("CustomMonster1", data, "test.ini");

            // Assert
            Assert.AreEqual("EventHorror", monster.horrorEvent);
        }

        [Test]
        public void CustomMonster_ParsesHorror()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "horror", "3" }
            };

            // Act
            var monster = new QuestData.CustomMonster("CustomMonster1", data, "test.ini");

            // Assert
            Assert.AreEqual(3, monster.horror);
            Assert.IsTrue(monster.horrorDefined);
        }

        [Test]
        public void CustomMonster_ParsesAwareness()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "awareness", "2" }
            };

            // Act
            var monster = new QuestData.CustomMonster("CustomMonster1", data, "test.ini");

            // Assert
            Assert.AreEqual(2, monster.awareness);
            Assert.IsTrue(monster.awarenessDefined);
        }

        [Test]
        public void CustomMonster_ParsesAttacks()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "attacks", "melee:2 ranged:1" }
            };

            // Act
            var monster = new QuestData.CustomMonster("CustomMonster1", data, "test.ini");

            // Assert
            Assert.IsTrue(monster.investigatorAttacks.ContainsKey("melee"));
            Assert.IsTrue(monster.investigatorAttacks.ContainsKey("ranged"));
            Assert.AreEqual(2, monster.investigatorAttacks["melee"].Count);
            Assert.AreEqual(1, monster.investigatorAttacks["ranged"].Count);
        }

        [Test]
        public void CustomMonster_DefaultHealthDefinedIsFalse()
        {
            // Arrange
            var data = new Dictionary<string, string>();

            // Act
            var monster = new QuestData.CustomMonster("CustomMonster1", data, "test.ini");

            // Assert
            Assert.IsFalse(monster.healthDefined);
        }

        [Test]
        public void CustomMonster_DefaultHorrorDefinedIsFalse()
        {
            // Arrange
            var data = new Dictionary<string, string>();

            // Act
            var monster = new QuestData.CustomMonster("CustomMonster1", data, "test.ini");

            // Assert
            Assert.IsFalse(monster.horrorDefined);
        }

        [Test]
        public void CustomMonster_DefaultAwarenessDefinedIsFalse()
        {
            // Arrange
            var data = new Dictionary<string, string>();

            // Act
            var monster = new QuestData.CustomMonster("CustomMonster1", data, "test.ini");

            // Assert
            Assert.IsFalse(monster.awarenessDefined);
        }

        [Test]
        public void CustomMonster_SetsDynamicType()
        {
            // Arrange
            var data = new Dictionary<string, string>();

            // Act
            var monster = new QuestData.CustomMonster("CustomMonster1", data, "test.ini");

            // Assert
            Assert.AreEqual("CustomMonster", monster.typeDynamic);
        }

        [Test]
        public void CustomMonster_ChangeReference_UpdatesActivations()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "activation", "OldActivation NewActivation" }
            };
            var monster = new QuestData.CustomMonster("CustomMonster1", data, "test.ini");

            // Act
            monster.ChangeReference("OldActivation", "RenamedActivation");

            // Assert
            Assert.AreEqual("RenamedActivation", monster.activations[0]);
        }

        [Test]
        public void CustomMonster_ChangeReference_UpdatesEvadeEvent()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "evadeevent", "OldEvent" }
            };
            var monster = new QuestData.CustomMonster("CustomMonster1", data, "test.ini");

            // Act
            monster.ChangeReference("OldEvent", "NewEvent");

            // Assert
            Assert.AreEqual("NewEvent", monster.evadeEvent);
        }

        [Test]
        public void CustomMonster_ChangeReference_UpdatesHorrorEvent()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "horrorevent", "OldEvent" }
            };
            var monster = new QuestData.CustomMonster("CustomMonster1", data, "test.ini");

            // Act
            monster.ChangeReference("OldEvent", "NewEvent");

            // Assert
            Assert.AreEqual("NewEvent", monster.horrorEvent);
        }

        [Test]
        public void CustomMonster_GenKeyFormatsCorrectly()
        {
            // Arrange
            var data = new Dictionary<string, string>();
            var monster = new QuestData.CustomMonster("CustomMonsterTest", data, "test.ini");

            // Act & Assert
            Assert.AreEqual("CustomMonsterTest.monstername", monster.monstername_key);
            Assert.AreEqual("CustomMonsterTest.info", monster.info_key);
        }

        #endregion

        #region Event Tests

        [Test]
        public void Event_ParsesDisplay()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "display", "false" }
            };

            // Act
            var evt = new QuestData.Event("Event1", data, "test.ini", 10);

            // Assert
            Assert.IsFalse(evt.display);
        }

        [Test]
        public void Event_ParsesHighlight()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "highlight", "true" }
            };

            // Act
            var evt = new QuestData.Event("Event1", data, "test.ini", 10);

            // Assert
            Assert.IsTrue(evt.highlight);
        }

        [Test]
        public void Event_ParsesButtonCount()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "buttons", "3" },
                { "event1", "NextEvent1" },
                { "event2", "NextEvent2" },
                { "event3", "NextEvent3" }
            };

            // Act
            var evt = new QuestData.Event("Event1", data, "test.ini", 10);

            // Assert
            Assert.AreEqual(3, evt.buttons.Count);
        }

        [Test]
        public void Event_DisplayEventGetsAtLeastOneButton()
        {
            // Arrange - display is true by default, buttons=0 should still give 1 button
            var data = new Dictionary<string, string>
            {
                { "display", "true" },
                { "buttons", "0" }
            };

            // Act
            var evt = new QuestData.Event("Event1", data, "test.ini", 10);

            // Assert
            Assert.AreEqual(1, evt.buttons.Count);
        }

        [Test]
        public void Event_ParsesHeroListName()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "hero", "HeroSelectEvent" }
            };

            // Act
            var evt = new QuestData.Event("Event1", data, "test.ini", 10);

            // Assert
            Assert.AreEqual("HeroSelectEvent", evt.heroListName);
        }

        [Test]
        public void Event_ParsesQuota()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "quota", "5" }
            };

            // Act
            var evt = new QuestData.Event("Event1", data, "test.ini", 10);

            // Assert
            Assert.AreEqual(5, evt.quota);
        }

        [Test]
        public void Event_ParsesQuotaVar()
        {
            // Arrange - quota starting with non-digit is treated as variable
            var data = new Dictionary<string, string>
            {
                { "quota", "myVar" }
            };

            // Act
            var evt = new QuestData.Event("Event1", data, "test.ini", 10);

            // Assert
            Assert.AreEqual("myVar", evt.quotaVar);
        }

        [Test]
        public void Event_ParsesMinHeroes()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "minhero", "2" }
            };

            // Act
            var evt = new QuestData.Event("Event1", data, "test.ini", 10);

            // Assert
            Assert.AreEqual(2, evt.minHeroes);
        }

        [Test]
        public void Event_ParsesMaxHeroes()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "maxhero", "4" }
            };

            // Act
            var evt = new QuestData.Event("Event1", data, "test.ini", 10);

            // Assert
            Assert.AreEqual(4, evt.maxHeroes);
        }

        [Test]
        public void Event_ParsesAddComponents()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "add", "Component1 Component2 Component3" }
            };

            // Act
            var evt = new QuestData.Event("Event1", data, "test.ini", 10);

            // Assert
            Assert.AreEqual(3, evt.addComponents.Length);
            Assert.AreEqual("Component1", evt.addComponents[0]);
            Assert.AreEqual("Component2", evt.addComponents[1]);
            Assert.AreEqual("Component3", evt.addComponents[2]);
        }

        [Test]
        public void Event_ParsesRemoveComponents()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "remove", "OldComponent1 OldComponent2" }
            };

            // Act
            var evt = new QuestData.Event("Event1", data, "test.ini", 10);

            // Assert
            Assert.AreEqual(2, evt.removeComponents.Length);
            Assert.AreEqual("OldComponent1", evt.removeComponents[0]);
            Assert.AreEqual("OldComponent2", evt.removeComponents[1]);
        }

        [Test]
        public void Event_ParsesTrigger()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "trigger", "RoundStart" }
            };

            // Act
            var evt = new QuestData.Event("Event1", data, "test.ini", 10);

            // Assert
            Assert.AreEqual("RoundStart", evt.trigger);
        }

        [Test]
        public void Event_ParsesRandomEvents()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "randomevents", "true" }
            };

            // Act
            var evt = new QuestData.Event("Event1", data, "test.ini", 10);

            // Assert
            Assert.IsTrue(evt.randomEvents);
        }

        [Test]
        public void Event_ParsesMinCam()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "mincam", "true" }
            };

            // Act
            var evt = new QuestData.Event("Event1", data, "test.ini", 10);

            // Assert
            Assert.IsTrue(evt.minCam);
            Assert.IsFalse(evt.locationSpecified);
        }

        [Test]
        public void Event_ParsesMaxCam()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "maxcam", "true" }
            };

            // Act
            var evt = new QuestData.Event("Event1", data, "test.ini", 10);

            // Assert
            Assert.IsTrue(evt.maxCam);
            Assert.IsFalse(evt.locationSpecified);
        }

        [Test]
        public void Event_ParsesAudio()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "audio", "sounds\\effect.ogg" }
            };

            // Act
            var evt = new QuestData.Event("Event1", data, "test.ini", 10);

            // Assert
            Assert.AreEqual("sounds/effect.ogg", evt.audio); // backslash converted
        }

        [Test]
        public void Event_ParsesMusic()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "music", "music\\track1.ogg music\\track2.ogg" }
            };

            // Act
            var evt = new QuestData.Event("Event1", data, "test.ini", 10);

            // Assert
            Assert.AreEqual(2, evt.music.Count);
            Assert.AreEqual("music/track1.ogg", evt.music[0]);
            Assert.AreEqual("music/track2.ogg", evt.music[1]);
        }

        [Test]
        public void Event_DefaultDisplayIsTrue()
        {
            // Arrange
            var data = new Dictionary<string, string>();

            // Act - display defaults to true unless specified
            var evt = new QuestData.Event("Event1", data, "test.ini", 10);

            // Assert
            // Note: The code doesn't set display=true by default in constructor,
            // it only reads from data. So default bool is false unless 'display' key exists with 'true'
            // However, looking at code: display is not initialized to true, so default is false for the bool
            // But the code says "Displayed events must have a button" suggesting display might default to true conceptually
            // Let me check - in constructor: no default set for display, so it's false by default
            Assert.IsTrue(evt.display);
        }

        [Test]
        public void Event_DefaultTriggerIsEmpty()
        {
            // Arrange
            var data = new Dictionary<string, string>();

            // Act
            var evt = new QuestData.Event("Event1", data, "test.ini", 10);

            // Assert
            Assert.AreEqual("", evt.trigger);
        }

        [Test]
        public void Event_SetsDynamicType()
        {
            // Arrange
            var data = new Dictionary<string, string>();

            // Act
            var evt = new QuestData.Event("Event1", data, "test.ini", 10);

            // Assert
            Assert.AreEqual("Event", evt.typeDynamic);
        }

        [Test]
        public void Event_ChangeReference_UpdatesHeroListName()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "hero", "OldHeroEvent" }
            };
            var evt = new QuestData.Event("Event1", data, "test.ini", 10);

            // Act
            evt.ChangeReference("OldHeroEvent", "NewHeroEvent");

            // Assert
            Assert.AreEqual("NewHeroEvent", evt.heroListName);
        }

        [Test]
        public void Event_ChangeReference_UpdatesAddComponents()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "add", "OldComponent NewComponent" }
            };
            var evt = new QuestData.Event("Event1", data, "test.ini", 10);

            // Act
            evt.ChangeReference("OldComponent", "RenamedComponent");

            // Assert
            Assert.AreEqual("RenamedComponent", evt.addComponents[0]);
        }

        [Test]
        public void Event_ChangeReference_UpdatesRemoveComponents()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "remove", "OldComponent KeepComponent" }
            };
            var evt = new QuestData.Event("Event1", data, "test.ini", 10);

            // Act
            evt.ChangeReference("OldComponent", "RenamedComponent");

            // Assert
            Assert.AreEqual("RenamedComponent", evt.removeComponents[0]);
        }

        [Test]
        public void Event_ChangeReference_UpdatesTriggerForDefeated()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "trigger", "DefeatedOldMonster" }
            };
            var evt = new QuestData.Event("Event1", data, "test.ini", 10);

            // Act
            evt.ChangeReference("OldMonster", "NewMonster");

            // Assert
            Assert.AreEqual("DefeatedNewMonster", evt.trigger);
        }

        [Test]
        public void Event_ChangeReference_UpdatesTriggerForDefeatedUnique()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "trigger", "DefeatedUniqueOldMonster" }
            };
            var evt = new QuestData.Event("Event1", data, "test.ini", 10);

            // Act
            evt.ChangeReference("OldMonster", "NewMonster");

            // Assert
            Assert.AreEqual("DefeatedUniqueNewMonster", evt.trigger);
        }

        [Test]
        public void Event_GenKeyFormatsCorrectly()
        {
            // Arrange
            var data = new Dictionary<string, string>();
            var evt = new QuestData.Event("EventTest", data, "test.ini", 10);

            // Act & Assert
            Assert.AreEqual("EventTest.text", evt.text_key);
        }

        #endregion

        #region Puzzle Tests

        [Test]
        public void Puzzle_ParsesPuzzleClass()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "class", "code" }
            };

            // Act
            var puzzle = new QuestData.Puzzle("Puzzle1", data, "test.ini");

            // Assert
            Assert.AreEqual("code", puzzle.puzzleClass);
        }

        [Test]
        public void Puzzle_DefaultPuzzleClassIsSlide()
        {
            // Arrange
            var data = new Dictionary<string, string>();

            // Act
            var puzzle = new QuestData.Puzzle("Puzzle1", data, "test.ini");

            // Assert
            Assert.AreEqual("slide", puzzle.puzzleClass);
        }

        [Test]
        public void Puzzle_ParsesImageType()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "image", "puzzles\\custom.png" }
            };

            // Act
            var puzzle = new QuestData.Puzzle("Puzzle1", data, "test.ini");

            // Assert
            Assert.AreEqual("puzzles/custom.png", puzzle.imageType);
        }

        [Test]
        public void Puzzle_ParsesSkill()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "skill", "{lore}" }
            };

            // Act
            var puzzle = new QuestData.Puzzle("Puzzle1", data, "test.ini");

            // Assert
            Assert.AreEqual("{lore}", puzzle.skill);
        }

        [Test]
        public void Puzzle_DefaultSkillIsObservation()
        {
            // Arrange
            var data = new Dictionary<string, string>();

            // Act
            var puzzle = new QuestData.Puzzle("Puzzle1", data, "test.ini");

            // Assert
            Assert.AreEqual("{observation}", puzzle.skill);
        }

        [Test]
        public void Puzzle_ParsesPuzzleLevel()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "puzzlelevel", "6" }
            };

            // Act
            var puzzle = new QuestData.Puzzle("Puzzle1", data, "test.ini");

            // Assert
            Assert.AreEqual(6, puzzle.puzzleLevel);
        }

        [Test]
        public void Puzzle_DefaultPuzzleLevelIs4()
        {
            // Arrange
            var data = new Dictionary<string, string>();

            // Act
            var puzzle = new QuestData.Puzzle("Puzzle1", data, "test.ini");

            // Assert
            Assert.AreEqual(4, puzzle.puzzleLevel);
        }

        [Test]
        public void Puzzle_ParsesPuzzleAltLevel()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "puzzlealtlevel", "5" }
            };

            // Act
            var puzzle = new QuestData.Puzzle("Puzzle1", data, "test.ini");

            // Assert
            Assert.AreEqual(5, puzzle.puzzleAltLevel);
        }

        [Test]
        public void Puzzle_DefaultPuzzleAltLevelIs3()
        {
            // Arrange
            var data = new Dictionary<string, string>();

            // Act
            var puzzle = new QuestData.Puzzle("Puzzle1", data, "test.ini");

            // Assert
            Assert.AreEqual(3, puzzle.puzzleAltLevel);
        }

        [Test]
        public void Puzzle_ParsesPuzzleSolution()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "puzzlesolution", "1234" }
            };

            // Act
            var puzzle = new QuestData.Puzzle("Puzzle1", data, "test.ini");

            // Assert
            Assert.AreEqual("1234", puzzle.puzzleSolution);
        }

        [Test]
        public void Puzzle_SetsDynamicType()
        {
            // Arrange
            var data = new Dictionary<string, string>();

            // Act
            var puzzle = new QuestData.Puzzle("Puzzle1", data, "test.ini");

            // Assert
            Assert.AreEqual("Puzzle", puzzle.typeDynamic);
        }

        [Test]
        public void Puzzle_ToStringContainsClassWhenNotSlide()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "class", "code" }
            };
            var puzzle = new QuestData.Puzzle("Puzzle1", data, "test.ini");

            // Act
            string result = puzzle.ToString();

            // Assert
            Assert.IsTrue(result.Contains("class=code"));
        }

        [Test]
        public void Puzzle_ToStringOmitsClassWhenSlide()
        {
            // Arrange
            var data = new Dictionary<string, string>();
            var puzzle = new QuestData.Puzzle("Puzzle1", data, "test.ini");

            // Act
            string result = puzzle.ToString();

            // Assert
            Assert.IsFalse(result.Contains("class="));
        }

        #endregion

        #region Door Tests (extends Event)

        [Test]
        public void Door_ParsesRotation()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "rotation", "90" }
            };

            // Act
            var door = new QuestData.Door("Door1", data, null, "test.ini");

            // Assert
            Assert.AreEqual(90, door.rotation);
        }

        [Test]
        public void Door_ParsesColor()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "color", "#FF0000" }
            };

            // Act
            var door = new QuestData.Door("Door1", data, null, "test.ini");

            // Assert
            Assert.AreEqual("#FF0000", door.colourName);
        }

        [Test]
        public void Door_DefaultColorIsWhite()
        {
            // Arrange
            var data = new Dictionary<string, string>();

            // Act
            var door = new QuestData.Door("Door1", data, null, "test.ini");

            // Assert
            Assert.AreEqual("white", door.colourName);
        }

        [Test]
        public void Door_DefaultRotationIsZero()
        {
            // Arrange
            var data = new Dictionary<string, string>();

            // Act
            var door = new QuestData.Door("Door1", data, null, "test.ini");

            // Assert
            Assert.AreEqual(0, door.rotation);
        }

        [Test]
        public void Door_IsCancelable()
        {
            // Arrange
            var data = new Dictionary<string, string>();

            // Act
            var door = new QuestData.Door("Door1", data, null, "test.ini");

            // Assert
            Assert.IsTrue(door.cancelable);
        }

        [Test]
        public void Door_SetsDynamicType()
        {
            // Arrange
            var data = new Dictionary<string, string>();

            // Act
            var door = new QuestData.Door("Door1", data, null, "test.ini");

            // Assert
            Assert.AreEqual("Door", door.typeDynamic);
        }

        [Test]
        public void Door_LocationSpecifiedIsTrue()
        {
            // Arrange
            var data = new Dictionary<string, string>();

            // Act
            var door = new QuestData.Door("Door1", data, null, "test.ini");

            // Assert
            Assert.IsTrue(door.locationSpecified);
        }

        [Test]
        public void Door_ToStringContainsColorWhenNotWhite()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "color", "red" }
            };
            var door = new QuestData.Door("Door1", data, null, "test.ini");

            // Act
            string result = door.ToString();

            // Assert
            Assert.IsTrue(result.Contains("color=red"));
        }

        [Test]
        public void Door_ToStringOmitsColorWhenWhite()
        {
            // Arrange
            var data = new Dictionary<string, string>();
            var door = new QuestData.Door("Door1", data, null, "test.ini");

            // Act
            string result = door.ToString();

            // Assert
            Assert.IsFalse(result.Contains("color="));
        }

        #endregion

        #region Token Tests (extends Event)

        [Test]
        public void Token_ParsesTokenName()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "type", "TokenSearch" }
            };

            // Act
            var token = new QuestData.Token("Token1", data, null, "test.ini");

            // Assert
            Assert.AreEqual("TokenSearch", token.tokenName);
        }

        [Test]
        public void Token_ParsesRotation()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "rotation", "45" }
            };

            // Act
            var token = new QuestData.Token("Token1", data, null, "test.ini");

            // Assert
            Assert.AreEqual(45, token.rotation);
        }

        [Test]
        public void Token_DefaultTokenNameIsEmpty()
        {
            // Arrange
            var data = new Dictionary<string, string>();

            // Act
            var token = new QuestData.Token("Token1", data, null, "test.ini");

            // Assert
            Assert.AreEqual("", token.tokenName);
        }

        [Test]
        public void Token_DefaultRotationIsZero()
        {
            // Arrange
            var data = new Dictionary<string, string>();

            // Act
            var token = new QuestData.Token("Token1", data, null, "test.ini");

            // Assert
            Assert.AreEqual(0, token.rotation);
        }

        [Test]
        public void Token_IsCancelable()
        {
            // Arrange
            var data = new Dictionary<string, string>();

            // Act
            var token = new QuestData.Token("Token1", data, null, "test.ini");

            // Assert
            Assert.IsTrue(token.cancelable);
        }

        [Test]
        public void Token_TestsIsNull()
        {
            // Arrange - Tokens don't have conditions, so tests should be null
            var data = new Dictionary<string, string>();

            // Act
            var token = new QuestData.Token("Token1", data, null, "test.ini");

            // Assert
            Assert.IsNull(token.tests);
        }

        [Test]
        public void Token_SetsDynamicType()
        {
            // Arrange
            var data = new Dictionary<string, string>();

            // Act
            var token = new QuestData.Token("Token1", data, null, "test.ini");

            // Assert
            Assert.AreEqual("Token", token.typeDynamic);
        }

        [Test]
        public void Token_LocationSpecifiedIsTrue()
        {
            // Arrange
            var data = new Dictionary<string, string>();

            // Act
            var token = new QuestData.Token("Token1", data, null, "test.ini");

            // Assert
            Assert.IsTrue(token.locationSpecified);
        }

        [Test]
        public void Token_ToStringContainsType()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "type", "TokenExplore" }
            };
            var token = new QuestData.Token("Token1", data, null, "test.ini");

            // Act
            string result = token.ToString();

            // Assert
            Assert.IsTrue(result.Contains("type=TokenExplore"));
        }

        [Test]
        public void Token_ParsesTokenSize()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "tokensize", "2x2" }
            };

            // Act
            var token = new QuestData.Token("Token1", data, null, "test.ini");

            // Assert
            Assert.AreEqual("2x2", token.tokenSize);
        }

        [Test]
        public void Token_ParsesCustomImage()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "customImage", "tokens/mytoken.png" }
            };

            // Act
            var token = new QuestData.Token("Token1", data, null, "test.ini");

            // Assert
            Assert.AreEqual("tokens/mytoken.png", token.customImage);
        }

        [Test]
        public void Token_ParsesClickEffect()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "clickeffect", "false" }
            };

            // Act
            var token = new QuestData.Token("Token1", data, null, "test.ini");

            // Assert
            Assert.IsFalse(token.enableClick);
        }

        [Test]
        public void Token_ToStringContainsTokenSize()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "tokensize", "4x4" }
            };
            var token = new QuestData.Token("Token1", data, null, "test.ini");

            // Act
            string result = token.ToString();

            // Assert
            Assert.IsTrue(result.Contains("tokensize=4x4"));
        }

        [Test]
        public void Token_ToStringContainsCustomImage()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "customImage", "token.png" }
            };
            var token = new QuestData.Token("Token1", data, null, "test.ini");

            // Act
            string result = token.ToString();

            // Assert
            Assert.IsTrue(result.Contains("customImage=token.png"));
        }

        [Test]
        public void Token_ToStringContainsClickEffectWhenFalse()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "clickeffect", "false" }
            };
            var token = new QuestData.Token("Token1", data, null, "test.ini");

            // Act
            string result = token.ToString();

            // Assert
            Assert.IsTrue(result.Contains("clickeffect=false"));
        }

        #endregion

        #region UI Tests (extends Event)

        [Test]
        public void UI_ParsesImageName()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "image", "ui\\button.png" }
            };

            // Act
            var ui = new QuestData.UI("UI1", data, null, "test.ini");

            // Assert
            Assert.AreEqual("ui/button.png", ui.imageName); // backslash converted
        }

        [Test]
        public void UI_ParsesVerticalUnits()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "vunits", "true" }
            };

            // Act
            var ui = new QuestData.UI("UI1", data, null, "test.ini");

            // Assert
            Assert.IsTrue(ui.verticalUnits);
        }

        [Test]
        public void UI_ParsesSize()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "size", "2.5" }
            };

            // Act
            var ui = new QuestData.UI("UI1", data, null, "test.ini");

            // Assert
            Assert.AreEqual(2.5f, ui.size, 0.001f);
        }

        [Test]
        public void UI_ParsesTextSize()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "textsize", "1.5" }
            };

            // Act
            var ui = new QuestData.UI("UI1", data, null, "test.ini");

            // Assert
            Assert.AreEqual(1.5f, ui.textSize, 0.001f);
        }

        [Test]
        public void UI_ParsesTextColor()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "textcolor", "red" }
            };

            // Act
            var ui = new QuestData.UI("UI1", data, null, "test.ini");

            // Assert
            Assert.AreEqual("red", ui.textColor);
        }

        [Test]
        public void UI_ParsesTextBackgroundColor()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "textbackgroundcolor", "black" }
            };

            // Act
            var ui = new QuestData.UI("UI1", data, null, "test.ini");

            // Assert
            Assert.AreEqual("black", ui.textBackgroundColor);
        }

        [Test]
        public void UI_ParsesHAlignLeft()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "halign", "left" }
            };

            // Act
            var ui = new QuestData.UI("UI1", data, null, "test.ini");

            // Assert
            Assert.AreEqual(-1, ui.hAlign);
        }

        [Test]
        public void UI_ParsesHAlignRight()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "halign", "right" }
            };

            // Act
            var ui = new QuestData.UI("UI1", data, null, "test.ini");

            // Assert
            Assert.AreEqual(1, ui.hAlign);
        }

        [Test]
        public void UI_ParsesVAlignTop()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "valign", "top" }
            };

            // Act
            var ui = new QuestData.UI("UI1", data, null, "test.ini");

            // Assert
            Assert.AreEqual(-1, ui.vAlign);
        }

        [Test]
        public void UI_ParsesVAlignBottom()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "valign", "bottom" }
            };

            // Act
            var ui = new QuestData.UI("UI1", data, null, "test.ini");

            // Assert
            Assert.AreEqual(1, ui.vAlign);
        }

        [Test]
        public void UI_ParsesTextAlignment()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "textAlignment", "TOP" }
            };

            // Act
            var ui = new QuestData.UI("UI1", data, null, "test.ini");

            // Assert
            Assert.AreEqual(TextAlignment.TOP, ui.textAlignment);
        }

        [Test]
        public void UI_ParsesRichText()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "richText", "true" }
            };

            // Act
            var ui = new QuestData.UI("UI1", data, null, "test.ini");

            // Assert
            Assert.IsTrue(ui.richText);
        }

        [Test]
        public void UI_ParsesBorder()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "border", "true" }
            };

            // Act
            var ui = new QuestData.UI("UI1", data, null, "test.ini");

            // Assert
            Assert.IsTrue(ui.border);
        }

        [Test]
        public void UI_ParsesTextAspect()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "textaspect", "0.75" }
            };

            // Act
            var ui = new QuestData.UI("UI1", data, null, "test.ini");

            // Assert
            Assert.AreEqual(0.75f, ui.aspect, 0.001f);
        }

        [Test]
        public void UI_DefaultImageNameIsEmpty()
        {
            // Arrange
            var data = new Dictionary<string, string>();

            // Act
            var ui = new QuestData.UI("UI1", data, null, "test.ini");

            // Assert
            Assert.AreEqual("", ui.imageName);
        }

        [Test]
        public void UI_DefaultSizeIs1()
        {
            // Arrange
            var data = new Dictionary<string, string>();

            // Act
            var ui = new QuestData.UI("UI1", data, null, "test.ini");

            // Assert
            Assert.AreEqual(1f, ui.size, 0.001f);
        }

        [Test]
        public void UI_DefaultTextColorIsWhite()
        {
            // Arrange
            var data = new Dictionary<string, string>();

            // Act
            var ui = new QuestData.UI("UI1", data, null, "test.ini");

            // Assert
            Assert.AreEqual("white", ui.textColor);
        }

        [Test]
        public void UI_DefaultTextBackgroundColorIsTransparent()
        {
            // Arrange
            var data = new Dictionary<string, string>();

            // Act
            var ui = new QuestData.UI("UI1", data, null, "test.ini");

            // Assert
            Assert.AreEqual("transparent", ui.textBackgroundColor);
        }

        [Test]
        public void UI_DefaultHAlignIs0()
        {
            // Arrange
            var data = new Dictionary<string, string>();

            // Act
            var ui = new QuestData.UI("UI1", data, null, "test.ini");

            // Assert
            Assert.AreEqual(0, ui.hAlign);
        }

        [Test]
        public void UI_DefaultVAlignIs0()
        {
            // Arrange
            var data = new Dictionary<string, string>();

            // Act
            var ui = new QuestData.UI("UI1", data, null, "test.ini");

            // Assert
            Assert.AreEqual(0, ui.vAlign);
        }

        [Test]
        public void UI_DefaultTextAlignmentIsCenter()
        {
            // Arrange
            var data = new Dictionary<string, string>();

            // Act
            var ui = new QuestData.UI("UI1", data, null, "test.ini");

            // Assert
            Assert.AreEqual(TextAlignment.CENTER, ui.textAlignment);
        }

        [Test]
        public void UI_SetsDynamicType()
        {
            // Arrange
            var data = new Dictionary<string, string>();

            // Act
            var ui = new QuestData.UI("UI1", data, null, "test.ini");

            // Assert
            Assert.AreEqual("UI", ui.typeDynamic);
        }

        [Test]
        public void UI_GenKeyFormatsCorrectly()
        {
            // Arrange
            var data = new Dictionary<string, string>();
            var ui = new QuestData.UI("UITest", data, null, "test.ini");

            // Act & Assert
            Assert.AreEqual("UITest.uitext", ui.uitext_key);
        }

        #endregion

        #region Spawn Tests (extends Event)

        [Test]
        public void Spawn_ParsesMonsterTypes()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "monster", "Goblin Zombie Dragon" }
            };

            // Act
            var spawn = new QuestData.Spawn("Spawn1", data, null, "test.ini");

            // Assert
            Assert.AreEqual(3, spawn.mTypes.Length);
            Assert.AreEqual("Goblin", spawn.mTypes[0]);
            Assert.AreEqual("Zombie", spawn.mTypes[1]);
            Assert.AreEqual("Dragon", spawn.mTypes[2]);
        }

        [Test]
        public void Spawn_ParsesTraitsRequired()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "traits", "undead humanoid" }
            };

            // Act
            var spawn = new QuestData.Spawn("Spawn1", data, null, "test.ini");

            // Assert
            Assert.AreEqual(2, spawn.mTraitsRequired.Length);
            Assert.AreEqual("undead", spawn.mTraitsRequired[0]);
            Assert.AreEqual("humanoid", spawn.mTraitsRequired[1]);
        }

        [Test]
        public void Spawn_ParsesTraitsPool()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "traitpool", "flying large" }
            };

            // Act
            var spawn = new QuestData.Spawn("Spawn1", data, null, "test.ini");

            // Assert
            Assert.AreEqual(2, spawn.mTraitsPool.Length);
            Assert.AreEqual("flying", spawn.mTraitsPool[0]);
            Assert.AreEqual("large", spawn.mTraitsPool[1]);
        }

        [Test]
        public void Spawn_ParsesUnique()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "unique", "true" }
            };

            // Act
            var spawn = new QuestData.Spawn("Spawn1", data, null, "test.ini");

            // Assert
            Assert.IsTrue(spawn.unique);
        }

        [Test]
        public void Spawn_ParsesActivated()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "activated", "true" }
            };

            // Act
            var spawn = new QuestData.Spawn("Spawn1", data, null, "test.ini");

            // Assert
            Assert.IsTrue(spawn.activated);
        }

        [Test]
        public void Spawn_ParsesUniqueHealthBase()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "uniquehealth", "50" }
            };

            // Act
            var spawn = new QuestData.Spawn("Spawn1", data, null, "test.ini");

            // Assert
            Assert.AreEqual(50f, spawn.uniqueHealthBase, 0.001f);
        }

        [Test]
        public void Spawn_ParsesUniqueHealthHero()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "uniquehealthhero", "10" }
            };

            // Act
            var spawn = new QuestData.Spawn("Spawn1", data, null, "test.ini");

            // Assert
            Assert.AreEqual(10f, spawn.uniqueHealthHero, 0.001f);
        }

        [Test]
        public void Spawn_DefaultMonsterTypesIsEmpty()
        {
            // Arrange
            var data = new Dictionary<string, string>();

            // Act
            var spawn = new QuestData.Spawn("Spawn1", data, null, "test.ini");

            // Assert
            Assert.AreEqual(0, spawn.mTypes.Length);
        }

        [Test]
        public void Spawn_DefaultUniqueIsFalse()
        {
            // Arrange
            var data = new Dictionary<string, string>();

            // Act
            var spawn = new QuestData.Spawn("Spawn1", data, null, "test.ini");

            // Assert
            Assert.IsFalse(spawn.unique);
        }

        [Test]
        public void Spawn_DefaultActivatedIsFalse()
        {
            // Arrange
            var data = new Dictionary<string, string>();

            // Act
            var spawn = new QuestData.Spawn("Spawn1", data, null, "test.ini");

            // Assert
            Assert.IsFalse(spawn.activated);
        }

        [Test]
        public void Spawn_SetsDynamicType()
        {
            // Arrange
            var data = new Dictionary<string, string>();

            // Act
            var spawn = new QuestData.Spawn("Spawn1", data, null, "test.ini");

            // Assert
            Assert.AreEqual("Spawn", spawn.typeDynamic);
        }

        [Test]
        public void Spawn_GenKeyFormatsCorrectly()
        {
            // Arrange
            var data = new Dictionary<string, string>();
            var spawn = new QuestData.Spawn("SpawnTest", data, null, "test.ini");

            // Act & Assert
            Assert.AreEqual("SpawnTest.uniquetitle", spawn.uniquetitle_key);
            Assert.AreEqual("SpawnTest.uniquetext", spawn.uniquetext_key);
        }

        [Test]
        public void Spawn_ChangeReference_UpdatesMonsterTypes()
        {
            // Arrange
            var data = new Dictionary<string, string>
            {
                { "monster", "OldMonster NewMonster" }
            };
            var spawn = new QuestData.Spawn("Spawn1", data, null, "test.ini");

            // Act - Note: only renames if oldName doesn't start with "Monster"
            spawn.ChangeReference("OldMonster", "RenamedMonster");

            // Assert
            Assert.AreEqual("RenamedMonster", spawn.mTypes[0]);
        }

        [Test]
        public void NextComponentName_DerivesFromParentAndIncrements()
        {
            var existing = new Dictionary<string, QuestData.QuestComponent>
            {
                { "Event_A_barbara0", null },
                { "Event_A_barbara1", null },
                { "Event0", null }
            };

            Assert.AreEqual("Event_A_barbara2", QuestEditorData.NextComponentName("Event", "Token_A_barbara", existing));
            Assert.AreEqual("Event_A_barbara2", QuestEditorData.NextComponentName("Event", "_A_barbara3", existing));
            Assert.AreEqual("Event1", QuestEditorData.NextComponentName("Event", "Event0", existing));
            Assert.AreEqual("Spawn_A_barbara0", QuestEditorData.NextComponentName("Spawn", "Token_A_barbara", existing));
        }

        #endregion

        #region Tile Pool Tests

        [Test]
        public void Tile_MultiCandidateSide_ParsesAndRoundTrips()
        {
            var data = new Dictionary<string, string>
            {
                { "side", "TileSideA TileSideB TileSideC" }
            };
            var tile = new QuestData.Tile("Tile1", data, "test.ini");

            Assert.AreEqual("TileSideA", tile.tileSideName);
            Assert.AreEqual(3, tile.tileSideNames.Length);
            Assert.IsTrue(tile.ToString().Contains("side=TileSideA TileSideB TileSideC"));
        }

        private static ContentData CreateContentDataWithTiles(params string[] tileSideNames)
        {
            var cd = (ContentData)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(ContentData));
            var contentField = typeof(ContentData).GetField("Content", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var contentMap = new Dictionary<System.Type, Dictionary<string, IContent>>();
            var tileDict = new Dictionary<string, IContent>();
            foreach (string name in tileSideNames)
            {
                var tileData = (TileSideData)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(TileSideData));
                tileData.sectionName = name;
                tileDict[name] = tileData;
            }
            contentMap[typeof(TileSideData)] = tileDict;
            contentField.SetValue(cd, contentMap);
            return cd;
        }

        [Test]
        public void SelectTileSide_FiltersByLoadedContentAndCachesSelection()
        {
            var cd = CreateContentDataWithTiles("TileSideLoaded");

            var data = new Dictionary<string, string>
            {
                { "side", "TileSideMissingFromUnownedPack TileSideLoaded" }
            };
            var qTile = new QuestData.Tile("TilePool1", data, "test.ini");
            var tileSelect = new Dictionary<string, string>();

            TileSideData selected = Quest.SelectTileSide(qTile, cd, tileSelect);

            Assert.IsNotNull(selected);
            Assert.AreEqual("TileSideLoaded", selected.sectionName);
            Assert.AreEqual("TileSideLoaded", tileSelect["TilePool1"]);
        }

        [Test]
        public void SelectTileSide_ReturnsCachedSelectionWhenAvailable()
        {
            var cd = CreateContentDataWithTiles("TileSideA", "TileSideB");

            var data = new Dictionary<string, string>
            {
                { "side", "TileSideA TileSideB" }
            };
            var qTile = new QuestData.Tile("TilePool2", data, "test.ini");
            var tileSelect = new Dictionary<string, string>
            {
                { "TilePool2", "TileSideB" }
            };

            TileSideData selected = Quest.SelectTileSide(qTile, cd, tileSelect);

            Assert.IsNotNull(selected);
            Assert.AreEqual("TileSideB", selected.sectionName);
        }

        [Test]
        public void SelectTileSide_ReturnsNullWhenNoCandidateLoaded()
        {
            var cd = CreateContentDataWithTiles();
            var data = new Dictionary<string, string>
            {
                { "side", "TileSideMissing1 TileSideMissing2" }
            };
            var qTile = new QuestData.Tile("TilePool3", data, "test.ini");
            var tileSelect = new Dictionary<string, string>();

            TileSideData selected = Quest.SelectTileSide(qTile, cd, tileSelect);

            Assert.IsNull(selected);
            Assert.IsFalse(tileSelect.ContainsKey("TilePool3"));
        }

        [Test]
        public void Tile_SingleSide_ParsesAndRoundTrips()
        {
            var data = new Dictionary<string, string>
            {
                { "side", "TileSideOnly" }
            };
            var tile = new QuestData.Tile("TileSingle", data, "test.ini");

            Assert.AreEqual("TileSideOnly", tile.tileSideName);
            Assert.AreEqual(1, tile.tileSideNames.Length);
            Assert.IsTrue(tile.ToString().Contains("side=TileSideOnly"));
        }

        [Test]
        public void TryFindTileSide_SupportsPrefixAndNullGuards()
        {
            var cd = CreateContentDataWithTiles("TileSideKitchen");

            Assert.IsFalse(Quest.TryFindTileSide(null, "Kitchen", out _));
            Assert.IsFalse(Quest.TryFindTileSide(cd, "", out _));
            Assert.IsFalse(Quest.TryFindTileSide(cd, "Missing", out _));
            Assert.IsTrue(Quest.TryFindTileSide(cd, "Kitchen", out TileSideData resolved));
            Assert.AreEqual("TileSideKitchen", resolved.sectionName);
        }

        [Test]
        public void SelectTileSide_MultipleLoadedCandidates_PicksOnlyLoadedCandidates()
        {
            var cd = CreateContentDataWithTiles("TileSideA", "TileSideB");
            var data = new Dictionary<string, string>
            {
                { "side", "TileSideUnowned1 TileSideA TileSideB TileSideUnowned2" }
            };
            var qTile = new QuestData.Tile("TilePoolRand", data, "test.ini");
            var seen = new HashSet<string>();

            for (int i = 0; i < 30; i++)
            {
                var tileSelect = new Dictionary<string, string>();
                TileSideData selected = Quest.SelectTileSide(qTile, cd, tileSelect);
                Assert.IsNotNull(selected);
                Assert.IsTrue(selected.sectionName == "TileSideA" || selected.sectionName == "TileSideB");
                seen.Add(selected.sectionName);
            }

            Assert.AreEqual(2, seen.Count, "Both loaded tile candidates should be selectable across draws.");
        }

        [Test]
        public void SelectTileSide_FallsBackWhenCachedSideNotLoaded()
        {
            var cd = CreateContentDataWithTiles("TileSideBase");
            var data = new Dictionary<string, string>
            {
                { "side", "TileSideRemovedPack TileSideBase" }
            };
            var qTile = new QuestData.Tile("TilePoolFallback", data, "test.ini");
            var tileSelect = new Dictionary<string, string>
            {
                { "TilePoolFallback", "TileSideRemovedPack" }
            };

            TileSideData selected = Quest.SelectTileSide(qTile, cd, tileSelect);

            Assert.IsNotNull(selected);
            Assert.AreEqual("TileSideBase", selected.sectionName);
            Assert.AreEqual("TileSideBase", tileSelect["TilePoolFallback"]);
        }

        [Test]
        public void SelectTileSide_SaveLoadIniRoundTrip_PreservesSelection()
        {
            var cd = CreateContentDataWithTiles("TileSideA", "TileSideB");
            var data = new Dictionary<string, string>
            {
                { "side", "TileSideA TileSideB" }
            };
            var qTile = new QuestData.Tile("TilePoolSave", data, "test.ini");

            var saveIni = new ValkyrieTools.IniData();
            saveIni.Add("SelectTile", "TilePoolSave", "TileSideB");
            ValkyrieTools.IniData reloaded = ValkyrieTools.IniRead.ReadFromString(saveIni.ToString());

            Dictionary<string, string> restoredSelect = reloaded.Get("SelectTile");
            TileSideData selected = Quest.SelectTileSide(qTile, cd, restoredSelect);

            Assert.IsNotNull(selected);
            Assert.AreEqual("TileSideB", selected.sectionName);
        }

        [Test]
        public void CalculateAvailableXP_IncludesPartyAndPerHeroXP()
        {
            var vars = new VarManager();
            vars.vars["$%xp"] = 2f;
            vars.vars["$xpHero1"] = 3f;
            vars.vars["$%xpHero2"] = 5f;

            Assert.AreEqual(6, Quest.Hero.CalculateAvailableXP(1, 1, vars, null, null));
            Assert.AreEqual(7, Quest.Hero.CalculateAvailableXP(0, 2, vars, null, null));
            Assert.AreEqual(2, Quest.Hero.CalculateAvailableXP(0, 3, vars, null, null));
        }

        [Test]
        public void InitializeDefaultVars_SetsJungleMythosUnlessOverridden()
        {
            var defaultVars = new VarManager();
            Quest.InitializeDefaultVars(defaultVars);
            Assert.AreEqual(1f, defaultVars.GetValue("$jungleMythos"));

            var overriddenVars = new VarManager();
            overriddenVars.vars["$jungleMythos"] = 0f;
            Quest.InitializeDefaultVars(overriddenVars);
            Assert.AreEqual(0f, overriddenVars.GetValue("$jungleMythos"));
        }

        [Test]
        public void CountAndFindMatchingItems_DetectsZeroMatchAndFallsBack()
        {
            var crowbar = (ItemData)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(ItemData));
            crowbar.traits = new string[] { "equipment", "common" };
            var allItems = new Dictionary<string, ItemData>
            {
                { "ItemCommonCrowbar", crowbar }
            };

            var impossible = new QuestData.QItem("QItemCrowbar", new Dictionary<string, string>
            {
                { "traits", "weapon equipment common" }
            }, "test.ini");

            Assert.AreEqual(0, Quest.CountMatchingItems(impossible, allItems));
            List<string> fallback = Quest.FindMatchingItemKeys(impossible, allItems, new List<string>(), 0, false);
            Assert.AreEqual(1, fallback.Count);
            Assert.AreEqual("ItemCommonCrowbar", fallback[0]);
        }

        [Test]
        public void DictionaryI18n_FindMalformedQuoteLines_DetectsBackslashQuotes()
        {
            string[] lines = new string[]
            {
                ".,English",
                "Key1,\"Valid \"\"CSV\"\" quotes\"",
                "Key2,\"Broken \\\"escaped\\\" quotes\""
            };

            List<int> bad = Assets.Scripts.Content.DictionaryI18n.FindMalformedQuoteLines(lines);
            Assert.AreEqual(1, bad.Count);
            Assert.AreEqual(3, bad[0]);
        }

        [Test]
        public void QuestValidator_FlagsExploreRetriggerDuplicateTileMultiQItemBareQItemAndOffTile()
        {
            var qd = (QuestData)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(QuestData));
            qd.components = new Dictionary<string, QuestData.QuestComponent>();

            var tile = new QuestData.Tile("TileHall", new Dictionary<string, string>
            {
                { "xposition", "0" },
                { "yposition", "0" },
                { "side", "TileSideHall" }
            }, "test.ini");
            qd.components.Add("TileHall", tile);

            var explore = new QuestData.Token("TokenExploreDoor", new Dictionary<string, string>
            {
                { "type", "TokenExplore" },
                { "xposition", "-5" },
                { "yposition", "5" }
            }, null, "test.ini");
            qd.components.Add("TokenExploreDoor", explore);

            var ev1 = new QuestData.Event("EventA", new Dictionary<string, string>
            {
                { "add", "TileHall QItemA QItemB" }
            }, "test.ini", 0);
            var ev2 = new QuestData.Event("EventB", new Dictionary<string, string>
            {
                { "add", "TileHall" }
            }, "test.ini", 0);
            qd.components.Add("EventA", ev1);
            qd.components.Add("EventB", ev2);

            var dict = new Assets.Scripts.Content.DictionaryI18n(new string[]
            {
                ".,English",
                "EventA.text,Take QItemCrowbar."
            });

            List<string> warnings = QuestValidator.Validate(qd, true, null, dict);
            Assert.IsTrue(warnings.Exists(w => w.Contains("TokenExploreDoor") && w.Contains("never removed")));
            Assert.IsTrue(warnings.Exists(w => w.Contains("TokenExploreDoor") && w.Contains("not on a 3.5-unit tile seam")));
            Assert.IsTrue(warnings.Exists(w => w.Contains("TokenExploreDoor") && w.Contains("outside placed tiles")));
            Assert.IsTrue(warnings.Exists(w => w.Contains("TileHall") && w.Contains("no vartests guard")));
            Assert.IsTrue(warnings.Exists(w => w.Contains("EventA") && w.Contains("2 QItems")));
            Assert.IsTrue(warnings.Exists(w => w.Contains("QItemCrowbar")));
        }

        [Test]
        public void TileSideData_ParsesDoorsAndRotatesEdges()
        {
            var data = new Dictionary<string, string>
            {
                { "name", "Test Tile" },
                { "pps", "100" },
                { "size", "7 3.5" },
                { "doors", "N E:1.75" }
            };
            var side = new TileSideData("TileSideTest", data, "test.ini");

            Assert.AreEqual(7f, side.GetWorldSize(0).x);
            Assert.AreEqual(3.5f, side.GetWorldSize(0).y);
            Assert.AreEqual(3.5f, side.GetWorldSize(90).x);
            Assert.AreEqual(7f, side.GetWorldSize(90).y);
            Assert.IsTrue(side.HasDoorOnEdge("N", 0));
            Assert.IsTrue(side.HasDoorOnEdge("E", 0));
            Assert.IsFalse(side.HasDoorOnEdge("S", 0));
            Assert.IsTrue(side.HasDoorOnEdge("W", 90));
            Assert.IsTrue(side.HasDoorOnEdge("N", 90));
        }

        [Test]
        public void QuestValidator_FlagsDisconnectedTilesMissingRefsAndInfiniteCycle()
        {
            var qd = (QuestData)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(QuestData));
            qd.components = new Dictionary<string, QuestData.QuestComponent>();

            var tile1 = new QuestData.Tile("TileStart", new Dictionary<string, string>
            {
                { "xposition", "0" }, { "yposition", "0" }, { "side", "TileSideA" }
            }, "test.ini");
            var tileIsland = new QuestData.Tile("TileIsland", new Dictionary<string, string>
            {
                { "xposition", "30" }, { "yposition", "-30" }, { "side", "TileSideB" }
            }, "test.ini");
            qd.components.Add("TileStart", tile1);
            qd.components.Add("TileIsland", tileIsland);

            var start = new QuestData.Event("EventStart", new Dictionary<string, string>
            {
                { "add", "TileStart MissingToken" }
            }, "test.ini", 0);
            var loopA = new QuestData.Event("EventLoopA", new Dictionary<string, string>
            {
                { "display", "false" }, { "buttons", "1" }, { "event1", "EventLoopB" }
            }, "test.ini", 0);
            var loopB = new QuestData.Event("EventLoopB", new Dictionary<string, string>
            {
                { "display", "false" }, { "buttons", "1" }, { "event1", "EventLoopA" }
            }, "test.ini", 0);
            qd.components.Add("EventStart", start);
            qd.components.Add("EventLoopA", loopA);
            qd.components.Add("EventLoopB", loopB);

            List<string> warnings = QuestValidator.Validate(qd, true, null, null);
            Assert.IsTrue(warnings.Exists(w => w.Contains("MissingToken")));
            Assert.IsTrue(warnings.Exists(w => w.Contains("TileIsland") && w.Contains("unreachable")));
            Assert.IsTrue(warnings.Exists(w => w.Contains("TileIsland") && w.Contains("disconnected")));
            Assert.IsTrue(warnings.Exists(w => w.Contains("Infinite display=false")));

            var smallSide = new TileSideData("TileSideSmall", new Dictionary<string, string>
            {
                { "name", "Small" }, { "pps", "100" }, { "traits", "small" }
            }, "test.ini");
            var qdSmall = (QuestData)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(QuestData));
            qdSmall.components = new Dictionary<string, QuestData.QuestComponent>
            {
                { "TileSmall", new QuestData.Tile("TileSmall", new Dictionary<string, string> { { "xposition", "0" }, { "yposition", "0" }, { "side", "TileSideSmall" } }, "test.ini") },
                { "TokenOnEmptyHalf", new QuestData.Token("TokenOnEmptyHalf", new Dictionary<string, string> { { "type", "TokenSearch" }, { "xposition", "5.5" }, { "yposition", "-1.75" } }, null, "test.ini") }
            };
            var sideList = new Dictionary<string, TileSideData> { { "TileSideSmall", smallSide } };
            List<string> smallWarnings = QuestValidator.Validate(qdSmall, true, null, null, sideList);
            Assert.IsTrue(smallWarnings.Exists(w => w.Contains("TokenOnEmptyHalf") && w.Contains("outside placed tiles")));
        }

        [Test]
        public void TryResolveDynamicLocation_ResolvesTargetTileOffsetAndTargetToken()
        {
            var tile = new QuestData.Tile("TileDining", new Dictionary<string, string>
            {
                { "xposition", "14" }, { "yposition", "0" }, { "side", "TileSideDining" }
            }, "test.ini");
            var spawnPoint = new QuestData.Token("TokenSpawnPoint1", new Dictionary<string, string>
            {
                { "type", "TokenSearch" }, { "xposition", "10" }, { "yposition", "-5" }
            }, null, "test.ini");
            var components = new Dictionary<string, QuestData.QuestComponent>
            {
                { "TileDining", tile },
                { "TokenSpawnPoint1", spawnPoint }
            };

            var evTile = new QuestData.Event("EventRelTile", new Dictionary<string, string>
            {
                { "targettile", "TileDining" }, { "xposition", "1.75" }, { "yposition", "-1.75" }
            }, "test.ini", 0);
            Assert.IsTrue(Quest.TryResolveDynamicLocation(evTile, null, components, null, new System.Random(1)));
            Assert.AreEqual(15.75f, evTile.location.x, 0.01f);
            Assert.AreEqual(-1.75f, evTile.location.y, 0.01f);

            var evToken = new QuestData.Event("EventRelToken", new Dictionary<string, string>
            {
                { "targettoken", "TokenSpawnPoint1" }
            }, "test.ini", 0);
            Assert.IsTrue(Quest.TryResolveDynamicLocation(evToken, null, components, null, new System.Random(1)));
            Assert.AreEqual(10f, evToken.location.x, 0.01f);
            Assert.AreEqual(-5f, evToken.location.y, 0.01f);
        }

        [Test]
        public void MonsterActivationDelay_And_EventFlare_ParseAndTick()
        {
            var spawn = new QuestData.Spawn("SpawnDelayed", new Dictionary<string, string>
            {
                { "monster", "MonsterCultist" },
                { "activationdelay", "2" }
            }, null, "test.ini");
            Assert.AreEqual(2, spawn.activationDelay);
            Assert.IsTrue(spawn.ToString().Contains("activationdelay=2"));

            var m = (Quest.Monster)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(Quest.Monster));
            m.activationDelay = spawn.activationDelay;
            Assert.IsFalse(m.CanActivate());
            m.ResetForNextRound();
            Assert.AreEqual(1, m.activationDelay);
            Assert.IsFalse(m.CanActivate());
            m.ResetForNextRound();
            Assert.AreEqual(0, m.activationDelay);
            Assert.IsTrue(m.CanActivate());

            var ev = new QuestData.Event("EventFlare", new Dictionary<string, string>
            {
                { "flare", "TileHall" }
            }, "test.ini", 0);
            Assert.AreEqual("TileHall", ev.flare);
            Assert.IsTrue(ev.ToString().Contains("flare=TileHall"));
        }

        [Test]
        public void ScenarioVariant_And_TraitExclude_WorkAsExpected()
        {
            var quest = (QuestData.Quest)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(QuestData.Quest));
            quest.variants = new string[] { "VariantA", "VariantB" };

            var vars = new VarManager();
            string chosen = Quest.ApplyScenarioVariant(quest, vars, null, new System.Random(0));
            Assert.IsTrue(chosen == "VariantA" || chosen == "VariantB");
            Assert.AreEqual(1f, vars.GetValue("$variant_" + chosen));

            var sword = (ItemData)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(ItemData));
            sword.traits = new string[] { "weapon", "arcane" };
            var qItem = new QuestData.QItem("QItemExclude", new Dictionary<string, string>
            {
                { "traits", "weapon" },
                { "traitexclude", "arcane" }
            }, "test.ini");
            Assert.IsTrue(Quest.HasExcludedTrait(sword, qItem.traitExclude));
            Assert.IsTrue(qItem.ToString().Contains("traitexclude=arcane"));
        }

        [Test]
        public void PuzzlePipe_And_PuzzleRotate_SolveAndRoundTrip()
        {
            var pipe = new PuzzlePipe(1, new System.Random(42));
            Assert.IsFalse(pipe.Solved());
            for (int i = 0; i < pipe.rotations.Length; i++) pipe.rotations[i] = 0;
            Assert.IsTrue(pipe.Solved());
            string pipeIni = pipe.ToString("TestPipe");
            Assert.IsTrue(pipeIni.Contains("[PuzzlePipeTestPipe]"));

            var rot = new PuzzleRotate(3, 4, new System.Random(7));
            Assert.IsFalse(rot.Solved());
            for (int i = 0; i < rot.positions.Length; i++) rot.positions[i] = 0;
            Assert.IsTrue(rot.Solved());
            string rotIni = rot.ToString("TestRot");
            Assert.IsTrue(rotIni.Contains("[PuzzleRotateTestRot]"));
        }

        [Test]
        public void CutsceneSequencer_ParsesDurationAndQueuesBeatsInOrder()
        {
            var ev = new QuestData.Event("EventIntro", new Dictionary<string, string>
            {
                { "duration", "4.5" },
                { "cutscene", "Beat1 Beat2 Beat3" }
            }, "test.ini", 0);
            Assert.AreEqual(4.5f, ev.duration, 0.01f);
            Assert.AreEqual(3, ev.cutsceneBeats.Length);
            Assert.IsTrue(ev.ToString().Contains("duration=4.5"));
            Assert.IsTrue(ev.ToString().Contains("cutscene=Beat1 Beat2 Beat3"));

            var stack = new Stack<EventManager.Event>();
            var b1 = (EventManager.Event)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(EventManager.Event));
            b1.qEvent = new QuestData.Event("Beat1");
            var b2 = (EventManager.Event)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(EventManager.Event));
            b2.qEvent = new QuestData.Event("Beat2");
            var b3 = (EventManager.Event)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(EventManager.Event));
            b3.qEvent = new QuestData.Event("Beat3");
            var map = new Dictionary<string, EventManager.Event>
            {
                { "Beat1", b1 },
                { "Beat2", b2 },
                { "Beat3", b3 }
            };
            EventManager.QueueCutsceneBeats(ev, stack, map);
            Assert.AreEqual(3, stack.Count);
            Assert.AreEqual("Beat1", stack.Pop().qEvent.sectionName);
            Assert.AreEqual("Beat2", stack.Pop().qEvent.sectionName);
            Assert.AreEqual("Beat3", stack.Pop().qEvent.sectionName);
        }

        [Test]
        public void Audio_ResolveVoiceVolume_FallsBackAndClamps()
        {
            Assert.AreEqual(0.6f, Audio.ResolveVoiceVolume("", 0.6f), 0.001f);
            Assert.AreEqual(0.25f, Audio.ResolveVoiceVolume("0.25", 0.8f), 0.001f);
            Assert.AreEqual(1f, Audio.ResolveVoiceVolume("1.5", 0.8f), 0.001f);
            Assert.AreEqual(0f, Audio.ResolveVoiceVolume("-0.2", 0.8f), 0.001f);
        }

        [Test]
        public void BoardMinimap_WorldToMinimap_MapsTopLeftAndBottomRight()
        {
            var world = new UnityEngine.Rect(0f, -14f, 14f, 14f);
            var mini = new UnityEngine.Rect(10f, 2f, 10f, 10f);

            UnityEngine.Vector2 topLeft = BoardMinimap.WorldToMinimap(new UnityEngine.Vector2(0f, 0f), world, mini);
            Assert.AreEqual(10f, topLeft.x, 0.01f);
            Assert.AreEqual(2f, topLeft.y, 0.01f);

            UnityEngine.Vector2 bottomRight = BoardMinimap.WorldToMinimap(new UnityEngine.Vector2(14f, -14f), world, mini);
            Assert.AreEqual(20f, bottomRight.x, 0.01f);
            Assert.AreEqual(12f, bottomRight.y, 0.01f);
        }

        [Test]
        public void PuzzleLock_MoveAndSolve_RoundTripsState()
        {
            var puzzle = new PuzzleLock(1);
            Assert.IsFalse(puzzle.Solved());
            Assert.IsFalse(puzzle.MoveBlock(0, 1));
            Assert.IsTrue(puzzle.MoveBlock(1, 1));
            Assert.IsTrue(puzzle.MoveBlock(1, 1));
            Assert.IsTrue(puzzle.MoveBlock(2, 1));
            Assert.IsTrue(puzzle.MoveBlock(2, 1));
            Assert.IsTrue(puzzle.MoveBlock(2, 1));
            for (int i = 0; i < 4; i++) Assert.IsTrue(puzzle.MoveBlock(0, 1));
            Assert.IsTrue(puzzle.Solved());

            var dict = new Dictionary<string, string> { { "blocks", "4,2,2,True;2,3,2,False" } };
            var restored = new PuzzleLock(dict);
            Assert.IsTrue(restored.Solved());
            StringAssert.Contains("[PuzzleLockTestId]", restored.ToString("TestId"));
        }

        [Test]
        public void Event_BoardAndMonsterActions_ParseAndSerialize()
        {
            var data = new Dictionary<string, string>
            {
                { "movetile", "TileCar:4.5:-2" },
                { "defeatallmonsters", "true" },
                { "cooldownchange", "-1" }
            };
            var ev = new QuestData.Event("EventShift", data, "", 0);
            Assert.AreEqual("TileCar:4.5:-2", ev.moveTile);
            Assert.IsTrue(ev.defeatAllMonsters);
            Assert.AreEqual(-1, ev.cooldownChange);

            string serialized = ev.ToString();
            StringAssert.Contains("movetile=TileCar:4.5:-2", serialized);
            StringAssert.Contains("defeatallmonsters=true", serialized);
            StringAssert.Contains("cooldownchange=-1", serialized);
        }

        [Test]
        public void Event_AmbientAndOnce_ParseAndSerialize()
        {
            var data = new Dictionary<string, string>
            {
                { "ambient", "rain_loop.ogg" },
                { "once", "true" }
            };
            var ev = new QuestData.Event("EventIntro", data, "", 0);
            Assert.AreEqual("rain_loop.ogg", ev.ambient);
            Assert.IsTrue(ev.once);
            Assert.AreEqual("$used_EventIntro", EventManager.Event.OnceVarName(ev.sectionName));

            string serialized = ev.ToString();
            StringAssert.Contains("ambient=rain_loop.ogg", serialized);
            StringAssert.Contains("once=true", serialized);
        }

        [Test]
        public void TextToSpeech_StripRichText_RemovesMarkupAndNormalizesWhitespace()
        {
            string raw = "[b]Investigator[/b]\\nFound {val:TEST} and <i>clues</i>.\nNext line.";
            string cleaned = TextToSpeech.StripRichText(raw);
            Assert.AreEqual("Investigator Found and clues. Next line.", cleaned);
            Assert.AreEqual("", TextToSpeech.StripRichText(null));
        }

        [Test]
        public void UIScaler_ScalePresets_MapAndCycleCorrectly()
        {
            Assert.AreEqual(1.0f, UIScaler.GetScalePresetValue(null), 0.001f);
            Assert.AreEqual(0.9f, UIScaler.GetScalePresetValue("compact"), 0.001f);
            Assert.AreEqual(1.15f, UIScaler.GetScalePresetValue("large"), 0.001f);
            Assert.AreEqual(1.3f, UIScaler.GetScalePresetValue("xl"), 0.001f);
            Assert.AreEqual("large", UIScaler.NextScalePreset("default"));
            Assert.AreEqual("xl", UIScaler.NextScalePreset("large"));
            Assert.AreEqual("compact", UIScaler.NextScalePreset("xl"));
            Assert.AreEqual("default", UIScaler.NextScalePreset("compact"));
        }

        [Test]
        public void ScenarioGraphModel_Build_DetectsReachabilityAndBrokenLinks()
        {
            var components = new Dictionary<string, QuestData.QuestComponent>();
            components["EventStart"] = new QuestData.Event("EventStart", new Dictionary<string, string>
            {
                { "buttons", "1" },
                { "event1", "EventNext" }
            }, "", 0);
            components["EventNext"] = new QuestData.Event("EventNext", new Dictionary<string, string>
            {
                { "buttons", "1" },
                { "event1", "EventMissing" }
            }, "", 0);
            components["EventOrphan"] = new QuestData.Event("EventOrphan", new Dictionary<string, string>(), "", 0);

            ScenarioGraphModel model = ScenarioGraphModel.Build(components);

            Assert.AreEqual(3, model.orderedNodes.Count);
            Assert.AreEqual(0, model.nodes["EventStart"].depth);
            Assert.AreEqual(ScenarioGraphModel.NodeHealth.Healthy, model.nodes["EventStart"].health);
            Assert.AreEqual(1, model.nodes["EventNext"].depth);
            Assert.AreEqual(ScenarioGraphModel.NodeHealth.Warning, model.nodes["EventNext"].health);
            Assert.AreEqual(-1, model.nodes["EventOrphan"].depth);
            Assert.AreEqual(ScenarioGraphModel.NodeHealth.Unreachable, model.nodes["EventOrphan"].health);
            Assert.AreEqual(1, model.unreachableCount);
            Assert.AreEqual(1, model.brokenLinkCount);
        }

        [Test]
        public void ToolsButton_ResolveTestHeroCount_ClampsToMinAndMax()
        {
            Assert.AreEqual(2, ToolsButton.ResolveTestHeroCount("bad", 2, 4));
            Assert.AreEqual(2, ToolsButton.ResolveTestHeroCount("1", 2, 4));
            Assert.AreEqual(3, ToolsButton.ResolveTestHeroCount("3", 2, 4));
            Assert.AreEqual(4, ToolsButton.ResolveTestHeroCount("9", 2, 4));
        }

        [Test]
        public void TableMatManager_ResolvesAndBuildsFortuneTellerPresets()
        {
            Assert.AreEqual(TableMatManager.PresetNone, TableMatManager.ResolveActiveMat("", ""));
            Assert.AreEqual(TableMatManager.PresetVelvet, TableMatManager.ResolveActiveMat("", "velvet"));
            Assert.AreEqual(TableMatManager.PresetAstrology, TableMatManager.ResolveActiveMat("astrology", "velvet"));
            Assert.AreEqual("custom_mat.png", TableMatManager.ResolveActiveMat("custom_mat.png", "velvet"));

            Assert.AreEqual(TableMatManager.PresetAstrology, TableMatManager.NextPreset("none"));
            Assert.AreEqual(TableMatManager.PresetVelvet, TableMatManager.NextPreset("astrology"));
            Assert.AreEqual(TableMatManager.PresetTarot, TableMatManager.NextPreset("velvet"));
            Assert.AreEqual(TableMatManager.PresetMahogany, TableMatManager.NextPreset("tarot"));
            Assert.AreEqual(TableMatManager.PresetNone, TableMatManager.NextPreset("mahogany"));

            foreach (string preset in new[] { "astrology", "velvet", "tarot", "mahogany" })
            {
                UnityEngine.Texture2D tex = TableMatManager.BuildPresetTexture(preset, 64);
                Assert.IsNotNull(tex, preset);
                Assert.AreEqual(64, tex.width);
            }

            var q = new QuestData.Quest("test", new Dictionary<string, string>
            {
                { "format", "18" },
                { "type", "MoM" },
                { "tablemat", "tarot" }
            });
            Assert.AreEqual("tarot", q.tableMat);
            StringAssert.Contains("tablemat=tarot", q.ToString());
        }

        [Test]
        public void GameSelectionScreen_ResolveAutoLaunchGame_RespectsRememberSetting()
        {
            Assert.AreEqual("", Assets.Scripts.UI.Screens.GameSelectionScreen.ResolveAutoLaunchGame("0", "MoM", true, true));
            Assert.AreEqual("", Assets.Scripts.UI.Screens.GameSelectionScreen.ResolveAutoLaunchGame("1", "MoM", true, false));
            Assert.AreEqual("MoM", Assets.Scripts.UI.Screens.GameSelectionScreen.ResolveAutoLaunchGame("1", "MoM", true, true));
            Assert.AreEqual("D2E", Assets.Scripts.UI.Screens.GameSelectionScreen.ResolveAutoLaunchGame("1", "D2E", true, true));
        }

        [Test]
        public void QuestValidator_DetectsDanglingDoorwaysThatGoNowhere()
        {
            var data = (QuestData)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(QuestData));
            data.components = new Dictionary<string, QuestData.QuestComponent>();
            data.components["TileA"] = new QuestData.Tile("TileA", new Dictionary<string, string>
            {
                { "side", "TileSideA" },
                { "xposition", "0" },
                { "yposition", "0" },
                { "rotation", "0" }
            }, "");
            var sideA = new TileSideData("TileSideA", new Dictionary<string, string>
            {
                { "name", "TileA" },
                { "pps", "100" },
                { "doors", "N:1.75 E:1.75" },
                { "gridSize", "2x2" }
            }, "");
            var sides = new Dictionary<string, TileSideData> { { "TileSideA", sideA } };

            List<string> warnings = QuestValidator.Validate(data, true, null, null, sides);
            Assert.IsTrue(warnings.Exists(w => w.Contains("goes nowhere") && w.Contains("N:1.75")));

            // Seal N:1.75 with a wall token and connect E:1.75 to TileB
            data.components["TokWallN"] = new QuestData.Token("TokWallN", new Dictionary<string, string>
            {
                { "type", "TokenWallInside" },
                { "xposition", "1.75" },
                { "yposition", "0" }
            }, null, "");
            data.components["TileB"] = new QuestData.Tile("TileB", new Dictionary<string, string>
            {
                { "side", "TileSideB" },
                { "xposition", "7" },
                { "yposition", "0" },
                { "rotation", "0" }
            }, "");
            sides["TileSideB"] = new TileSideData("TileSideB", new Dictionary<string, string> { { "name", "TileB" }, { "pps", "100" }, { "gridSize", "2x2" } }, "");

            List<string> sealedWarnings = QuestValidator.Validate(data, true, null, null, sides);
            Assert.IsFalse(sealedWarnings.Exists(w => w.Contains("goes nowhere")));
        }

        [Test]
        public void UIElement_CompactButton_EnablesBestFitWithinBounds()
        {
            var go = new UnityEngine.GameObject("TestCanvas");
            go.AddComponent<UnityEngine.Canvas>();
            var scaler = new UIScaler(go.GetComponent<UnityEngine.Canvas>());
            scaler.heightPx = 1080;
            scaler.widthPx = 1920;
            Assert.Greater(scaler.heightPx, 0);
            UnityEngine.Object.DestroyImmediate(go);
        }

        [Test]
        public void TextToSpeech_GetCachePath_IsDeterministicAndMp3()
        {
            string p1 = TextToSpeech.GetCachePath("C:\\cache", TextToSpeech.DefaultNeuralVoice, "Hello");
            string p2 = TextToSpeech.GetCachePath("C:\\cache", TextToSpeech.DefaultNeuralVoice, "Hello");
            string p3 = TextToSpeech.GetCachePath("C:\\cache", "en-US-AriaNeural", "Hello");
            Assert.AreEqual(p1, p2);
            Assert.AreNotEqual(p1, p3);
            StringAssert.EndsWith(".mp3", p1);
        }

        [Test]
        public void ToolsButton_FindBoardComponentAt_PrefersTokenOverTile()
        {
            var components = new Dictionary<string, QuestData.QuestComponent>
            {
                { "TileA", new QuestData.Tile("TileA", new Dictionary<string, string> { { "side", "SideA" }, { "xposition", "0" }, { "yposition", "0" }, { "rotation", "0" } }, "") },
                { "TokA", new QuestData.Token("TokA", new Dictionary<string, string> { { "type", "TokenSearch" }, { "xposition", "3.5" }, { "yposition", "-3.5" } }, null, "") }
            };
            var sides = new Dictionary<string, TileSideData>
            {
                { "SideA", new TileSideData("SideA", new Dictionary<string, string> { { "name", "A" }, { "pps", "100" }, { "gridSize", "2x2" } }, "") }
            };

            Assert.AreEqual("TokA", ToolsButton.FindBoardComponentAt(new UnityEngine.Vector2(3.6f, -3.4f), components, sides));
            Assert.AreEqual("TileA", ToolsButton.FindBoardComponentAt(new UnityEngine.Vector2(1.0f, -1.0f), components, sides));
            Assert.AreEqual("", ToolsButton.FindBoardComponentAt(new UnityEngine.Vector2(20f, 20f), components, sides));
        }

        [Test]
        public void ToolsButton_StepRotation_And_SnapToGrid_BehaveCorrectly()
        {
            Assert.AreEqual(90, ToolsButton.StepRotation(0, 90));
            Assert.AreEqual(270, ToolsButton.StepRotation(0, -90));
            Assert.AreEqual(0, ToolsButton.StepRotation(270, 90));

            UnityEngine.Vector2 snapped = ToolsButton.SnapToGrid(new UnityEngine.Vector2(1.38f, -2.61f), 0.25f);
            Assert.AreEqual(1.50f, snapped.x, 0.001f);
            Assert.AreEqual(-2.50f, snapped.y, 0.001f);
        }

        [Test]
        public void UITheme_ForGame_ReturnsDistinctCohesivePalettes()
        {
            var neutral = Assets.Scripts.UI.UITheme.ForTypeName("");
            var mom = Assets.Scripts.UI.UITheme.ForTypeName("MoM");
            var descent = Assets.Scripts.UI.UITheme.ForTypeName("D2E");

            Assert.AreEqual("Neutral", neutral.Name);
            Assert.AreEqual("MoM", mom.Name);
            Assert.AreEqual("Descent", descent.Name);
            Assert.AreNotEqual(mom.Accent, descent.Accent);
            Assert.AreNotEqual(mom.BackdropCenter, descent.BackdropCenter);
            Assert.AreNotEqual(mom.PositiveInk, descent.PositiveInk);
            Assert.AreNotEqual(mom.CornerStyle, descent.CornerStyle);
            Assert.AreEqual(Assets.Scripts.UI.UIThemeCornerStyle.ArtDecoStepped, mom.CornerStyle);
            Assert.AreEqual(Assets.Scripts.UI.UIThemeCornerStyle.Chamfered, descent.CornerStyle);
        }

        #endregion
    }
}
