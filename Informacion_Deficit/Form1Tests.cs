using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Data;
using Informacion_Deficit;

namespace Informacion_Deficit.Tests
{
    [TestClass]
    public class Form1Tests
    {
        [TestMethod]
        public void CalculoMW_CalculaCorrectamente_ConDatosValidos()
        {
            // Arrange
            var form = new Form1();
            var aseguramientosTable = new PSFVDataSet.ap_AseguramientosDataTable();
            var lisApagonCFGTable = new SIGEREDataSet.ap_lisApagonCFGDataTable();

            // Agregar datos de prueba a lisApagonCFG (MW afectados)
            var rowCFG1 = lisApagonCFGTable.NewRow();
            rowCFG1[5] = 100.0; // MW
            lisApagonCFGTable.Rows.Add(rowCFG1);

            var rowCFG2 = lisApagonCFGTable.NewRow();
            rowCFG2[5] = 50.0;
            lisApagonCFGTable.Rows.Add(rowCFG2);

            // Agregar datos de prueba a aseguramientos (MW asegurados)
            var rowAseg1 = aseguramientosTable.NewRow();
            rowAseg1[5] = 75.0; // MW
            aseguramientosTable.Rows.Add(rowAseg1);

            // Act
            // Usar reflexión para acceder al método privado
            var method = typeof(Form1).GetMethod("calculoMW", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            method.Invoke(form, new object[] { aseguramientosTable, lisApagonCFGTable });

            // Assert
            // Verificar cálculos (mwAf = 150, mwAseg = 75)
            // Nota: Los labels no se pueden verificar directamente, pero podemos verificar las variables privadas
            var mwAsegField = typeof(Form1).GetField("mwAseg", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var mwAfField = typeof(Form1).GetField("mwAf", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

            double mwAseg = (double)mwAsegField.GetValue(form);
            double mwAf = (double)mwAfField.GetValue(form);

            Assert.AreEqual(75.0, mwAseg);
            Assert.AreEqual(150.0, mwAf);
        }

        [TestMethod]
        public void CalculoMW_ManejaTablasVacias()
        {
            // Arrange
            var form = new Form1();
            var aseguramientosTable = new PSFVDataSet.ap_AseguramientosDataTable();
            var lisApagonCFGTable = new SIGEREDataSet.ap_lisApagonCFGDataTable();

            // Act
            var method = typeof(Form1).GetMethod("calculoMW", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            method.Invoke(form, new object[] { aseguramientosTable, lisApagonCFGTable });

            // Assert
            var mwAsegField = typeof(Form1).GetField("mwAseg", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var mwAfField = typeof(Form1).GetField("mwAf", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

            double mwAseg = (double)mwAsegField.GetValue(form);
            double mwAf = (double)mwAfField.GetValue(form);

            Assert.AreEqual(0.0, mwAseg);
            Assert.AreEqual(0.0, mwAf);
        }
    }
}