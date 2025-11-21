using Demo.Console.CustomExceptions;
using Demo.Console.Utils;

namespace Demo.Console.Test.Utils
{
    public class MathUtilsTest
    {
        [Fact]
        public void Addition_DeuxEntiers()
        {
            // Arrange (préparation)
            int nb1 = 5;
            int nb2 = 2;
            int resultat = 7;

            // Action (Code à tester)
            int actual = MathUtils.Addition(nb1, nb2);

            // Assert (Validation)
            Assert.Equal(resultat, actual);
        }

        [Fact]
        public void Addition_PositifEtNegatif()
        {
            // Arrange (préparation)
            int nb1 = 5;
            int nb2 = -2;
            int resultat = 3;

            // Action (Code à tester)
            int actual = MathUtils.Addition(nb1, nb2);

            // Assert (Validation)
            Assert.Equal(resultat, actual);
        }

        [Fact]
        public void Addition_2Negatif()
        {
            // Arrange (préparation)
            int nb1 = -5;
            int nb2 = -2;
            int resultat = -7;

            // Action (Code à tester)
            int actual = MathUtils.Addition(nb1, nb2);

            // Assert (Validation)
            Assert.Equal(resultat, actual);
        }

        [Fact]
        public void Addition_MaxValuePlus1()
        {
            // Arrange (préparation)
            int nb1 = int.MaxValue;
            int nb2 = 1;

            // Action (Code à tester)
            Assert.Throws<MathUtilsException>(() =>
            {
                MathUtils.Addition(nb1, nb2);
            });
        }

        [Fact]
        public void Addition_MaxValueMoins1()
        {
            // Arrange (préparation)
            int nb1 = int.MaxValue;
            int nb2 = -1;
            int resultat = 0x7ffffffe; // Max value -1 en hexadécimal

            // Action (Code à tester)           
            int actual = MathUtils.Addition(nb1, nb2);

            // Assert (Validation)
            Assert.Equal(resultat, actual);
        }

        [Fact]
        public void Addition_MinValueMoins1()
        {
            // Arrange (préparation)
            int nb1 = int.MinValue;
            int nb2 = -1;

            // Action (Code à tester)
            Assert.Throws<MathUtilsException>(() =>
            {
                MathUtils.Addition(nb1, nb2);
            });
        }

        [Fact]
        public void Addition_MinValuePlus1()
        {
            // Arrange (préparation)
            int nb1 = int.MinValue;
            int nb2 = 1;
            int resultat = -2147483647;

            // Action (Code à tester)           
            int actual = MathUtils.Addition(nb1, nb2);

            // Assert (Validation)
            Assert.Equal(resultat, actual);
        }

        [Fact]
        public void Addition_int_float()
        {
            // Arrange (préparation)
            int nb1 = 2;
            float nb2 = 1.2f;
            int resultat = 3;

            // Action (Code à tester)           
            int actual= MathUtils.Addition(nb1, nb2);

            // Assert (Validation)
            Assert.Equal(resultat, actual);
        }

        [Fact]
        public void Addition_float_int()
        {
            // Arrange (préparation)
            float nb1 = 2.5f;
            int nb2 = 2;
            float resultat = 4.5f;

            // Action (Code à tester)           
            float actual = MathUtils.Addition(nb1, nb2);

            // Assert (Validation)
            Assert.Equal(resultat, actual);
        }

        [Fact]
        public void Addition_tableau_ints()
        {
            // Arrange (préparation)
            int[] tab = [1, 2, 3];
            int resultat = 6;

            // Action (Code à tester)           
            int actual = MathUtils.Addition(tab);

            // Assert (Validation)
            Assert.Equal(resultat, actual);
        }

        [Fact]
        public void Addition_tableau_ints_negatifs()
        {
            // Arrange (préparation)
            int[] tab = [-1, -2, -3];
            int resultat = -6;

            // Action (Code à tester)           
            int actual = MathUtils.Addition(tab);

            // Assert (Validation)
            Assert.Equal(resultat, actual);
        }

        [Fact]
        public void Addition_tableau_ints_negatifs_positifs()
        {
            // Arrange (préparation)
            int[] tab = [-1, 2, -3];
            int resultat = -2;

            // Action (Code à tester)           
            int actual = MathUtils.Addition(tab);

            // Assert (Validation)
            Assert.Equal(resultat, actual);
        }

        [Fact]
        public void Addition_tableau_zero()
        {
            // Arrange (préparation)
            int[] tab = [0,0,0];
            int resultat = 0;

            // Action (Code à tester)           
            int actual = MathUtils.Addition(tab);

            // Assert (Validation)
            Assert.Equal(resultat, actual);
        }

        [Fact]
        public void Addition_tableau_vide()
        {
            // Arrange (préparation)
            int[] tab = [];

            Assert.Throws<MathUtilsException>(() =>
            {
                MathUtils.Addition(tab);
            });
        }
    }
}