using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;

namespace UnityEngine
{
	// Token: 0x02000014 RID: 20
	public sealed class Grid : GridLayout
	{
		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600003F RID: 63 RVA: 0x00002488 File Offset: 0x00000688
		// (set) Token: 0x06000040 RID: 64 RVA: 0x0000249E File Offset: 0x0000069E
		public new Vector3 cellSize
		{
			get
			{
				Vector3 vector;
				this.get_cellSize_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_cellSize_Injected(ref value);
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000041 RID: 65 RVA: 0x000024A8 File Offset: 0x000006A8
		// (set) Token: 0x06000042 RID: 66 RVA: 0x000024BE File Offset: 0x000006BE
		public new Vector3 cellGap
		{
			get
			{
				Vector3 vector;
				this.get_cellGap_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_cellGap_Injected(ref value);
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000043 RID: 67 RVA: 0x000024C8 File Offset: 0x000006C8
		// (set) Token: 0x06000045 RID: 69 RVA: 0x0000257F File Offset: 0x0000077F
		public new GridLayout.CellLayout cellLayout
		{
			get
			{
				return Grid.get_cellLayoutDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Grid.set_cellLayoutDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000046 RID: 70 RVA: 0x00002595 File Offset: 0x00000795
		// (set) Token: 0x06000047 RID: 71 RVA: 0x000025A7 File Offset: 0x000007A7
		public new GridLayout.CellSwizzle cellSwizzle
		{
			get
			{
				return Grid.get_cellSwizzleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Grid.set_cellSwizzleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x06000048 RID: 72 RVA: 0x000025C0 File Offset: 0x000007C0
		public static Vector3 Swizzle(GridLayout.CellSwizzle swizzle, Vector3 position)
		{
			Vector3 vector;
			Grid.Swizzle_Injected(swizzle, ref position, out vector);
			return vector;
		}

		// Token: 0x06000049 RID: 73 RVA: 0x000025D8 File Offset: 0x000007D8
		public static Vector3 InverseSwizzle(GridLayout.CellSwizzle swizzle, Vector3 position)
		{
			Vector3 vector;
			Grid.InverseSwizzle_Injected(swizzle, ref position, out vector);
			return vector;
		}

		// Token: 0x0600004A RID: 74 RVA: 0x000025F0 File Offset: 0x000007F0
		public Vector3 GetCellCenterLocal(Vector3Int position)
		{
			return base.CellToLocalInterpolated(position + base.GetLayoutCellCenter());
		}

		// Token: 0x0600004B RID: 75 RVA: 0x0000261C File Offset: 0x0000081C
		public Vector3 GetCellCenterWorld(Vector3Int position)
		{
			return base.LocalToWorld(base.CellToLocalInterpolated(position + base.GetLayoutCellCenter()));
		}

		// Token: 0x0600004C RID: 76 RVA: 0x0000264B File Offset: 0x0000084B
		public new void get_cellSize_Injected(out Vector3 ret)
		{
			Grid.get_cellSize_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00002661 File Offset: 0x00000861
		public void set_cellSize_Injected(ref Vector3 value)
		{
			Grid.set_cellSize_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00002677 File Offset: 0x00000877
		public new void get_cellGap_Injected(out Vector3 ret)
		{
			Grid.get_cellGap_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x0600004F RID: 79 RVA: 0x0000268D File Offset: 0x0000088D
		public void set_cellGap_Injected(ref Vector3 value)
		{
			Grid.set_cellGap_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x06000050 RID: 80 RVA: 0x000026A3 File Offset: 0x000008A3
		public static void Swizzle_Injected(GridLayout.CellSwizzle swizzle, ref Vector3 position, out Vector3 ret)
		{
			Grid.Swizzle_InjectedDelegateField(swizzle, ref position, out ret);
		}

		// Token: 0x06000051 RID: 81 RVA: 0x000026BB File Offset: 0x000008BB
		public static void InverseSwizzle_Injected(GridLayout.CellSwizzle swizzle, ref Vector3 position, out Vector3 ret)
		{
			Grid.InverseSwizzle_InjectedDelegateField(swizzle, ref position, out ret);
		}

		// Token: 0x0400001D RID: 29
		private static readonly Grid.get_cellLayoutDelegate get_cellLayoutDelegateField = IL2CPP.ResolveICall<Grid.get_cellLayoutDelegate>("UnityEngine.Grid::get_cellLayout");

		// Token: 0x0400001E RID: 30
		private static readonly Grid.set_cellLayoutDelegate set_cellLayoutDelegateField = IL2CPP.ResolveICall<Grid.set_cellLayoutDelegate>("UnityEngine.Grid::set_cellLayout");

		// Token: 0x0400001F RID: 31
		private static readonly Grid.get_cellSwizzleDelegate get_cellSwizzleDelegateField = IL2CPP.ResolveICall<Grid.get_cellSwizzleDelegate>("UnityEngine.Grid::get_cellSwizzle");

		// Token: 0x04000020 RID: 32
		private static readonly Grid.set_cellSwizzleDelegate set_cellSwizzleDelegateField = IL2CPP.ResolveICall<Grid.set_cellSwizzleDelegate>("UnityEngine.Grid::set_cellSwizzle");

		// Token: 0x04000021 RID: 33
		private static readonly Grid.get_cellSize_InjectedDelegate get_cellSize_InjectedDelegateField = IL2CPP.ResolveICall<Grid.get_cellSize_InjectedDelegate>("UnityEngine.Grid::get_cellSize_Injected");

		// Token: 0x04000022 RID: 34
		private static readonly Grid.set_cellSize_InjectedDelegate set_cellSize_InjectedDelegateField = IL2CPP.ResolveICall<Grid.set_cellSize_InjectedDelegate>("UnityEngine.Grid::set_cellSize_Injected");

		// Token: 0x04000023 RID: 35
		private static readonly Grid.get_cellGap_InjectedDelegate get_cellGap_InjectedDelegateField = IL2CPP.ResolveICall<Grid.get_cellGap_InjectedDelegate>("UnityEngine.Grid::get_cellGap_Injected");

		// Token: 0x04000024 RID: 36
		private static readonly Grid.set_cellGap_InjectedDelegate set_cellGap_InjectedDelegateField = IL2CPP.ResolveICall<Grid.set_cellGap_InjectedDelegate>("UnityEngine.Grid::set_cellGap_Injected");

		// Token: 0x04000025 RID: 37
		private static readonly Grid.Swizzle_InjectedDelegate Swizzle_InjectedDelegateField = IL2CPP.ResolveICall<Grid.Swizzle_InjectedDelegate>("UnityEngine.Grid::Swizzle_Injected");

		// Token: 0x04000026 RID: 38
		private static readonly Grid.InverseSwizzle_InjectedDelegate InverseSwizzle_InjectedDelegateField = IL2CPP.ResolveICall<Grid.InverseSwizzle_InjectedDelegate>("UnityEngine.Grid::InverseSwizzle_Injected");

		// Token: 0x02000015 RID: 21
		// (Invoke) Token: 0x06000053 RID: 83
		private delegate GridLayout.CellLayout get_cellLayoutDelegate(IntPtr @this);

		// Token: 0x02000016 RID: 22
		// (Invoke) Token: 0x06000055 RID: 85
		private delegate void set_cellLayoutDelegate(IntPtr @this, GridLayout.CellLayout value);

		// Token: 0x02000017 RID: 23
		// (Invoke) Token: 0x06000057 RID: 87
		private delegate GridLayout.CellSwizzle get_cellSwizzleDelegate(IntPtr @this);

		// Token: 0x02000018 RID: 24
		// (Invoke) Token: 0x06000059 RID: 89
		private delegate void set_cellSwizzleDelegate(IntPtr @this, GridLayout.CellSwizzle value);

		// Token: 0x02000019 RID: 25
		// (Invoke) Token: 0x0600005B RID: 91
		private delegate void get_cellSize_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x0200001A RID: 26
		// (Invoke) Token: 0x0600005D RID: 93
		private delegate void set_cellSize_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x0200001B RID: 27
		// (Invoke) Token: 0x0600005F RID: 95
		private delegate void get_cellGap_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x0200001C RID: 28
		// (Invoke) Token: 0x06000061 RID: 97
		private delegate void set_cellGap_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x0200001D RID: 29
		// (Invoke) Token: 0x06000063 RID: 99
		private delegate void Swizzle_InjectedDelegate(GridLayout.CellSwizzle swizzle, IntPtr position, [Out] IntPtr ret);

		// Token: 0x0200001E RID: 30
		// (Invoke) Token: 0x06000065 RID: 101
		private delegate void InverseSwizzle_InjectedDelegate(GridLayout.CellSwizzle swizzle, IntPtr position, [Out] IntPtr ret);
	}
}
