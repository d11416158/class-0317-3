using System;

public class Test
{
	private int Mid;

    public int MyMid
	{
		get
		{
			return Mid;
		}
		set
		{
			if (value < 0 || value > 100)
			{
				Mid = 0;
			}
			else
			{
				Mid = value;
			}
		}
	}

public int MyFinalPrice
	{
		get
		{
			return Final;
		}
		set
		{ if (value < 0 || value > 100)
			{
				Final = 0;
			}
			else
			{
				Final = value;
			}
			set
	
		{
				if (value < 0 || value > 100)
				{
					Final = 0;
				}
				else
				{
					MyFinalPrice = value;
                }
			}
		}
	}
