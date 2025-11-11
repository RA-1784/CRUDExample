namespace XUnit
{
    public class UnitTest1
    {
        [Fact]
        public void Test1()
        {
            //Arrgane:Delcaring the varibale
            MyMath m = new MyMath();
            int input1=10 ,input2 = 5;
            //Act:Calling method
         int actual=   m.Add(input1, input2);
            //Assert:compare expect value and actudal value
            Assert.Equal(expected,actual);
        }
    }
}