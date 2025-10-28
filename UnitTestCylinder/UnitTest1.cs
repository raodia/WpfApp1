using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using WpfApp1;

namespace UnitTestCylinder
{
    [TestClass]
    public class CylinderTests
    {
        [TestMethod]
        public void CylinderVolume_h1andr1_314()
        {
            double h = 1;
            double r = 1;
            double expected = 3.14;

            MainWindow some = new MainWindow();
            double? actual = some.findVolume(h, r);

            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void CylinderVolume_hneg1andrneg1_error()
        {
            double h = -1;
            double r = -1;
            double? expected = null;

            MainWindow some = new MainWindow();
            double? actual = some.findVolume(h, r);

            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void CylinderVolume_h1andrneg1_error()
        {
            double h = 1;
            double r = -1;
            double? expected = null;

            MainWindow some = new MainWindow();
            double? actual = some.findVolume(h, r);

            Assert.AreEqual(expected, actual);

        }

        [TestMethod]
        public void CylinderVolume_hneg1andr1_error()
        {
            double h = -1;
            double r = 1;
            double? expected = null;

            MainWindow some = new MainWindow();
            double? actual = some.findVolume(h, r);

            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void CylinderVolume_h1andr0_error()
        {
            double h = 1;
            double r = 0;
            double? expected = null;

            MainWindow some = new MainWindow();
            double? actual = some.findVolume(h, r);

            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void CylinderVolume_h0andr1_error()
        {
            double h = 0;
            double r = 1;
            double? expected = null;

            MainWindow some = new MainWindow();
            double? actual = some.findVolume(h, r);

            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void CylinderVolume_h0andr0_error()
        {
            double h = 0;
            double r = 0;
            double? expected = null;

            MainWindow some = new MainWindow();
            double? actual = some.findVolume(h, r);

            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void CylinderVolume_h1000andr1_3141dot59()
        {
            double h = 1000;
            double r = 1;
            double? expected = 3141.59;

            MainWindow some = new MainWindow();
            double? actual = some.findVolume(h, r);

            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void CylinderVolume_h1001andr1_error()
        {
            double h = 1001;
            double r = 1;
            double? expected = null;

            MainWindow some = new MainWindow();
            double? actual = some.findVolume(h, r);

            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void CylinderVolume_h1andr1000_3141dot59()
        {
            double h = 1;
            double r = 1000;
            double? expected = 3141592.65;

            MainWindow some = new MainWindow();
            double? actual = some.findVolume(h, r);

            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void CylinderVolume_h1andr1001_error()
        {
            double h = 1;
            double r = 1001;
            double? expected = null;

            MainWindow some = new MainWindow();
            double? actual = some.findVolume(h, r);

            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void CylinderVolume_h1000andr1000_3141592653()
        {
            double h = 1000;
            double r = 1000;
            double? expected = 3141592653.59;

            MainWindow some = new MainWindow();
            double? actual = some.findVolume(h, r);

            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void CylinderVolume_hnullandrnull_100dot53()
        {
            double h = 2;
            double r = 4;
            double? expected = 100.53;

            MainWindow some = new MainWindow();
            double? actual = some.findVolume(h, r);

            Assert.AreEqual(expected, actual);
        }
    }
}
