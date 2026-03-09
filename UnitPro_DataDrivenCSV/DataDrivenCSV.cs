using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;

namespace UnitPro_DataDrivenCSV
{
    [TestClass]
    public class DataDrivenCSV
    {
        private IWebDriver _driver;
        [TestInitialize]
        public void DriverInit()
        {
            _driver = new ChromeDriver();
            _driver.Navigate().GoToUrl("https://adactinhotelapp.com/");
            _driver.Manage().Window.Maximize();
        }
        [TestCleanup]
        public void DriverKill()
        {
            if (_driver != null)
            {
                _driver.Quit();
                _driver = null;
            }
        }
        public static IEnumerable<object[]> GetCSVTestData()
        {
            var csvFilePath = @"C:\My Directory\Automation Scripts\DataSets\User_Activity_Data.csv";
            var csvData = File.ReadAllLines(csvFilePath);
            for (int i = 1; i < csvData.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(csvData[i]))
                    continue;
                var records = csvData[i].Split(',');
                if (records.Length >= 2)
                {
                    
                    yield return new object[]
                        { q
                           records[0].Trim(),
                           records[1].Trim()
                        };
                }
            }
        }
        [TestMethod]
        [DynamicData(nameof(GetCSVTestData),DynamicDataSourceType.Method)]
        public void TC_CSVData(string _username, string _password)
        {
            _driver.FindElement(By.Id("username")).SendKeys(_username);
            _driver.FindElement(By.Id("password")).SendKeys(_password);
            _driver.FindElement(By.Id("login")).Click();
        }
    }
}
