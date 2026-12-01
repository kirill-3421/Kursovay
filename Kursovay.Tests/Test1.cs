using Microsoft.VisualStudio.TestTools.UnitTesting;
using Kursovay.States;
using Kursovay.Infrastructure;
using Kursovay.Tests;

namespace Kursovay.Tests
{
    [TestClass]
    public class SystemTests
    {
        /// <summary>
        /// тест 1 - проверка паттерна Состояние
        /// </summary>
        [TestMethod]
        public void StudentState_CanTransition_FromEnrolledToGraduated_ReturnsTrue()
        {
            var currentState = new EnrolledState();
            var newState = new GraduatedState();

            bool canTransition = currentState.CanTransitionTo(newState);

            Assert.IsTrue(canTransition, "Ученик из статуса 'Обучается' должен мочь перейти в 'Выпущен'");
        }

        /// <summary>
        /// проверка перехода из "Обучается" в "Выпущен"
        /// </summary>
        [TestMethod]
        public void StudentState_CannotTransition_FromGraduatedToExpelled_ReturnsFalse()
        {
            var currentState = new GraduatedState();
            var newState = new ExpelledState();

            bool canTransition = currentState.CanTransitionTo(newState);

            Assert.IsFalse(canTransition, "Выпущенный ученик не может быть отчислен");
        }

        /// <summary>
        /// тест 2 - проверка хеширования паролей
        /// </summary>
        [TestMethod]
        public void PasswordHasher_SameInput_ReturnsSameHash()
        {
            string password = "MySecretPassword123";

            string hash1 = PasswordHasher.HashPassword(password);
            string hash2 = PasswordHasher.HashPassword(password);

            Assert.AreEqual(hash1, hash2, "Хеши для одного и того же пароля должны совпадать");
            Assert.AreNotEqual(password, hash1, "Хеш не должен совпадать с исходным паролем");
        }
    }
}