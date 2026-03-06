// See https://aka.ms/new-console-template for more information
using System;

class CommissionWorker : Employee
{
    private double salary;
    private double comm_rate;
    private double sales;

    public CommissionWorker() : base()
    {
        salary = 0;
        comm_rate = 0;
        sales = 0;
    }

    public CommissionWorker(int id, string first, string last, double sal, double rate, double sale)
        : base(id, first, last)
    {
        salary = sal;
        comm_rate = rate;
        sales = sale;
    }

    public override string displayData()
    {
        return base.displayData() + " Salary: " + salary + " Rate: " + comm_rate + " Sales: " + sales;
    }

    public override double earnings()
    {
        return (sales * comm_rate) + (salary / 52);
    }
}
