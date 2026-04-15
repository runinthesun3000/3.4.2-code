using System;
using UnityEngine;

// Token: 0x02000211 RID: 529
public static class GizmosHelper
{
	// Token: 0x06000DF3 RID: 3571 RVA: 0x0000DBA3 File Offset: 0x0000BDA3
	public static void DrawString(Vector3 position, string val)
	{
		GizmosHelper.DrawString(position, Vector3.one, val);
	}

	// Token: 0x06000DF4 RID: 3572 RVA: 0x0003FDD8 File Offset: 0x0003DFD8
	public static void DrawString(Vector3 position, Vector3 scale, string val)
	{
		Vector3 zero = Vector3.zero;
		for (int i = 0; i < val.Length; i++)
		{
			switch (val[i])
			{
			case '0':
				GizmosHelper.DrawChar_0(position + zero, scale);
				break;
			case '1':
				GizmosHelper.DrawChar_1(position + zero, scale);
				break;
			case '2':
				GizmosHelper.DrawChar_2(position + zero, scale);
				break;
			case '3':
				GizmosHelper.DrawChar_3(position + zero, scale);
				break;
			case '4':
				GizmosHelper.DrawChar_4(position + zero, scale);
				break;
			case '5':
				GizmosHelper.DrawChar_5(position + zero, scale);
				break;
			case '6':
				GizmosHelper.DrawChar_6(position + zero, scale);
				break;
			case '7':
				GizmosHelper.DrawChar_7(position + zero, scale);
				break;
			case '8':
				GizmosHelper.DrawChar_8(position + zero, scale);
				break;
			case '9':
				GizmosHelper.DrawChar_9(position + zero, scale);
				break;
			}
			zero.x += 0.3f * scale.x;
		}
	}

	// Token: 0x06000DF5 RID: 3573 RVA: 0x0003FF10 File Offset: 0x0003E110
	private static void DrawChar_0(Vector3 position, Vector3 scale)
	{
		Vector3[,] array = new Vector3[4, 2];
		array[0, 0] = GizmosHelper.d0_0;
		array[0, 1] = GizmosHelper.d1_0;
		array[1, 0] = GizmosHelper.d1_0;
		array[1, 1] = GizmosHelper.d1_2;
		array[2, 0] = GizmosHelper.d1_2;
		array[2, 1] = GizmosHelper.d0_2;
		array[3, 0] = GizmosHelper.d0_2;
		array[3, 1] = GizmosHelper.d0_0;
		GizmosHelper.DrawChar(position, ref array, 4, scale);
	}

	// Token: 0x06000DF6 RID: 3574 RVA: 0x0003FF98 File Offset: 0x0003E198
	private static void DrawChar_1(Vector3 position, Vector3 scale)
	{
		Vector3[,] array = new Vector3[2, 2];
		array[0, 0] = GizmosHelper.d0_1;
		array[0, 1] = GizmosHelper.d1_0;
		array[1, 0] = GizmosHelper.d1_0;
		array[1, 1] = GizmosHelper.d1_2;
		GizmosHelper.DrawChar(position, ref array, 2, scale);
	}

	// Token: 0x06000DF7 RID: 3575 RVA: 0x0003FFEC File Offset: 0x0003E1EC
	private static void DrawChar_2(Vector3 position, Vector3 scale)
	{
		Vector3[,] array = new Vector3[5, 2];
		array[0, 0] = GizmosHelper.d0_0;
		array[0, 1] = GizmosHelper.d1_0;
		array[1, 0] = GizmosHelper.d1_0;
		array[1, 1] = GizmosHelper.d1_1;
		array[2, 0] = GizmosHelper.d1_1;
		array[2, 1] = GizmosHelper.d0_1;
		array[3, 0] = GizmosHelper.d0_1;
		array[3, 1] = GizmosHelper.d0_2;
		array[4, 0] = GizmosHelper.d0_2;
		array[4, 1] = GizmosHelper.d1_2;
		GizmosHelper.DrawChar(position, ref array, 5, scale);
	}

	// Token: 0x06000DF8 RID: 3576 RVA: 0x00040090 File Offset: 0x0003E290
	private static void DrawChar_3(Vector3 position, Vector3 scale)
	{
		Vector3[,] array = new Vector3[4, 2];
		array[0, 0] = GizmosHelper.d0_0;
		array[0, 1] = GizmosHelper.d1_0;
		array[1, 0] = GizmosHelper.d1_0;
		array[1, 1] = GizmosHelper.d1_2;
		array[2, 0] = GizmosHelper.d0_1;
		array[2, 1] = GizmosHelper.d1_1;
		array[3, 0] = GizmosHelper.d0_2;
		array[3, 1] = GizmosHelper.d1_2;
		GizmosHelper.DrawChar(position, ref array, 4, scale);
	}

	// Token: 0x06000DF9 RID: 3577 RVA: 0x00040118 File Offset: 0x0003E318
	private static void DrawChar_4(Vector3 position, Vector3 scale)
	{
		Vector3[,] array = new Vector3[3, 2];
		array[0, 0] = GizmosHelper.d1_1;
		array[0, 1] = GizmosHelper.d0_1;
		array[1, 0] = GizmosHelper.d0_1;
		array[1, 1] = GizmosHelper.d1_0;
		array[2, 0] = GizmosHelper.d1_0;
		array[2, 1] = GizmosHelper.d1_2;
		GizmosHelper.DrawChar(position, ref array, 3, scale);
	}

	// Token: 0x06000DFA RID: 3578 RVA: 0x00040188 File Offset: 0x0003E388
	private static void DrawChar_5(Vector3 position, Vector3 scale)
	{
		Vector3[,] array = new Vector3[5, 2];
		array[0, 0] = GizmosHelper.d0_0;
		array[0, 1] = GizmosHelper.d1_0;
		array[1, 0] = GizmosHelper.d0_0;
		array[1, 1] = GizmosHelper.d0_1;
		array[2, 0] = GizmosHelper.d1_1;
		array[2, 1] = GizmosHelper.d0_1;
		array[3, 0] = GizmosHelper.d1_1;
		array[3, 1] = GizmosHelper.d1_2;
		array[4, 0] = GizmosHelper.d0_2;
		array[4, 1] = GizmosHelper.d1_2;
		GizmosHelper.DrawChar(position, ref array, 5, scale);
	}

	// Token: 0x06000DFB RID: 3579 RVA: 0x0004022C File Offset: 0x0003E42C
	private static void DrawChar_6(Vector3 position, Vector3 scale)
	{
		Vector3[,] array = new Vector3[6, 2];
		array[0, 0] = GizmosHelper.d0_0;
		array[0, 1] = GizmosHelper.d1_0;
		array[1, 0] = GizmosHelper.d0_0;
		array[1, 1] = GizmosHelper.d0_1;
		array[2, 0] = GizmosHelper.d1_1;
		array[2, 1] = GizmosHelper.d0_1;
		array[3, 0] = GizmosHelper.d1_1;
		array[3, 1] = GizmosHelper.d1_2;
		array[4, 0] = GizmosHelper.d0_2;
		array[4, 1] = GizmosHelper.d1_2;
		array[5, 0] = GizmosHelper.d0_2;
		array[5, 1] = GizmosHelper.d0_1;
		GizmosHelper.DrawChar(position, ref array, 6, scale);
	}

	// Token: 0x06000DFC RID: 3580 RVA: 0x000402E8 File Offset: 0x0003E4E8
	private static void DrawChar_7(Vector3 position, Vector3 scale)
	{
		Vector3[,] array = new Vector3[2, 2];
		array[0, 0] = GizmosHelper.d0_0;
		array[0, 1] = GizmosHelper.d1_0;
		array[1, 0] = GizmosHelper.d1_0;
		array[1, 1] = GizmosHelper.d1_2;
		GizmosHelper.DrawChar(position, ref array, 2, scale);
	}

	// Token: 0x06000DFD RID: 3581 RVA: 0x0004033C File Offset: 0x0003E53C
	private static void DrawChar_8(Vector3 position, Vector3 scale)
	{
		Vector3[,] array = new Vector3[7, 2];
		array[0, 0] = GizmosHelper.d0_0;
		array[0, 1] = GizmosHelper.d1_0;
		array[1, 0] = GizmosHelper.d0_1;
		array[1, 1] = GizmosHelper.d1_1;
		array[2, 0] = GizmosHelper.d0_2;
		array[2, 1] = GizmosHelper.d1_2;
		array[3, 0] = GizmosHelper.d0_0;
		array[3, 1] = GizmosHelper.d0_1;
		array[4, 0] = GizmosHelper.d1_0;
		array[4, 1] = GizmosHelper.d1_1;
		array[5, 0] = GizmosHelper.d0_1;
		array[5, 1] = GizmosHelper.d0_2;
		array[6, 0] = GizmosHelper.d1_1;
		array[6, 1] = GizmosHelper.d1_2;
		GizmosHelper.DrawChar(position, ref array, 7, scale);
	}

	// Token: 0x06000DFE RID: 3582 RVA: 0x00040414 File Offset: 0x0003E614
	private static void DrawChar_9(Vector3 position, Vector3 scale)
	{
		Vector3[,] array = new Vector3[6, 2];
		array[0, 0] = GizmosHelper.d0_0;
		array[0, 1] = GizmosHelper.d1_0;
		array[1, 0] = GizmosHelper.d0_1;
		array[1, 1] = GizmosHelper.d1_1;
		array[2, 0] = GizmosHelper.d0_2;
		array[2, 1] = GizmosHelper.d1_2;
		array[3, 0] = GizmosHelper.d0_0;
		array[3, 1] = GizmosHelper.d0_1;
		array[4, 0] = GizmosHelper.d1_0;
		array[4, 1] = GizmosHelper.d1_1;
		array[5, 0] = GizmosHelper.d1_1;
		array[5, 1] = GizmosHelper.d1_2;
		GizmosHelper.DrawChar(position, ref array, 6, scale);
	}

	// Token: 0x06000DFF RID: 3583 RVA: 0x000404D0 File Offset: 0x0003E6D0
	private static void DrawChar(Vector3 position, ref Vector3[,] points, int cols, Vector3 scale)
	{
		for (int i = 0; i < cols; i++)
		{
			points[i, 0].Scale(scale);
			points[i, 1].Scale(scale);
			Gizmos.DrawLine(position + points[i, 0] * 0.025f, position + points[i, 1] * 0.025f);
		}
	}

	// Token: 0x0400092F RID: 2351
	private static Vector3 d0_0 = new Vector3(-5f, 5f, 0f);

	// Token: 0x04000930 RID: 2352
	private static Vector3 d1_0 = new Vector3(5f, 5f, 0f);

	// Token: 0x04000931 RID: 2353
	private static Vector3 d0_1 = new Vector3(-5f, 0f, 0f);

	// Token: 0x04000932 RID: 2354
	private static Vector3 d1_1 = new Vector3(5f, 0f, 0f);

	// Token: 0x04000933 RID: 2355
	private static Vector3 d0_2 = new Vector3(-5f, -5f, 0f);

	// Token: 0x04000934 RID: 2356
	private static Vector3 d1_2 = new Vector3(5f, -5f, 0f);
}
