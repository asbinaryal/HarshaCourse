namespace CRUDTests
{
    public class UnitTest1
    {
        [Fact]
        public void Test1()
        {
            //Arrange
            MyMath mm= new MyMath();
            int i1=10 ,i2 = 20;
            int expected = 30;
            //Act
           int actual = mm.Add(i1, i2);
            //Assert
            Assert.Equal(expected, actual);
        }
    }
}