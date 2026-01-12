using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Il2CppMono.Globalization.Unicode
{
	// Token: 0x02000058 RID: 88
	public class MSCompatUnicodeTableUtil : Object
	{
		// Token: 0x06000214 RID: 532 RVA: 0x0000D258 File Offset: 0x0000B458
		// Note: this type is marked as 'beforefieldinit'.
		static MSCompatUnicodeTableUtil()
		{
			Il2CppClassPointerStore<MSCompatUnicodeTableUtil>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "Mono.Globalization.Unicode", "MSCompatUnicodeTableUtil");
			MSCompatUnicodeTableUtil.NativeFieldInfoPtr_Ignorable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MSCompatUnicodeTableUtil>.NativeClassPtr, "Ignorable");
			MSCompatUnicodeTableUtil.NativeFieldInfoPtr_Category = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MSCompatUnicodeTableUtil>.NativeClassPtr, "Category");
			MSCompatUnicodeTableUtil.NativeFieldInfoPtr_Level1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MSCompatUnicodeTableUtil>.NativeClassPtr, "Level1");
			MSCompatUnicodeTableUtil.NativeFieldInfoPtr_Level2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MSCompatUnicodeTableUtil>.NativeClassPtr, "Level2");
			MSCompatUnicodeTableUtil.NativeFieldInfoPtr_Level3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MSCompatUnicodeTableUtil>.NativeClassPtr, "Level3");
			MSCompatUnicodeTableUtil.NativeFieldInfoPtr_CjkCHS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MSCompatUnicodeTableUtil>.NativeClassPtr, "CjkCHS");
			MSCompatUnicodeTableUtil.NativeFieldInfoPtr_Cjk = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MSCompatUnicodeTableUtil>.NativeClassPtr, "Cjk");
		}

		// Token: 0x06000215 RID: 533 RVA: 0x0000215C File Offset: 0x0000035C
		public MSCompatUnicodeTableUtil(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000216 RID: 534 RVA: 0x0000D30C File Offset: 0x0000B50C
		// (set) Token: 0x06000217 RID: 535 RVA: 0x0000D337 File Offset: 0x0000B537
		public unsafe static CodePointIndexer Ignorable
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MSCompatUnicodeTableUtil.NativeFieldInfoPtr_Ignorable, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CodePointIndexer>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MSCompatUnicodeTableUtil.NativeFieldInfoPtr_Ignorable, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000218 RID: 536 RVA: 0x0000D34C File Offset: 0x0000B54C
		// (set) Token: 0x06000219 RID: 537 RVA: 0x0000D377 File Offset: 0x0000B577
		public unsafe static CodePointIndexer Category
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MSCompatUnicodeTableUtil.NativeFieldInfoPtr_Category, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CodePointIndexer>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MSCompatUnicodeTableUtil.NativeFieldInfoPtr_Category, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x0600021A RID: 538 RVA: 0x0000D38C File Offset: 0x0000B58C
		// (set) Token: 0x0600021B RID: 539 RVA: 0x0000D3B7 File Offset: 0x0000B5B7
		public unsafe static CodePointIndexer Level1
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MSCompatUnicodeTableUtil.NativeFieldInfoPtr_Level1, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CodePointIndexer>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MSCompatUnicodeTableUtil.NativeFieldInfoPtr_Level1, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x0600021C RID: 540 RVA: 0x0000D3CC File Offset: 0x0000B5CC
		// (set) Token: 0x0600021D RID: 541 RVA: 0x0000D3F7 File Offset: 0x0000B5F7
		public unsafe static CodePointIndexer Level2
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MSCompatUnicodeTableUtil.NativeFieldInfoPtr_Level2, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CodePointIndexer>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MSCompatUnicodeTableUtil.NativeFieldInfoPtr_Level2, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x0600021E RID: 542 RVA: 0x0000D40C File Offset: 0x0000B60C
		// (set) Token: 0x0600021F RID: 543 RVA: 0x0000D437 File Offset: 0x0000B637
		public unsafe static CodePointIndexer Level3
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MSCompatUnicodeTableUtil.NativeFieldInfoPtr_Level3, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CodePointIndexer>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MSCompatUnicodeTableUtil.NativeFieldInfoPtr_Level3, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x06000220 RID: 544 RVA: 0x0000D44C File Offset: 0x0000B64C
		// (set) Token: 0x06000221 RID: 545 RVA: 0x0000D477 File Offset: 0x0000B677
		public unsafe static CodePointIndexer CjkCHS
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MSCompatUnicodeTableUtil.NativeFieldInfoPtr_CjkCHS, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CodePointIndexer>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MSCompatUnicodeTableUtil.NativeFieldInfoPtr_CjkCHS, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000222 RID: 546 RVA: 0x0000D48C File Offset: 0x0000B68C
		// (set) Token: 0x06000223 RID: 547 RVA: 0x0000D4B7 File Offset: 0x0000B6B7
		public unsafe static CodePointIndexer Cjk
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MSCompatUnicodeTableUtil.NativeFieldInfoPtr_Cjk, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CodePointIndexer>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MSCompatUnicodeTableUtil.NativeFieldInfoPtr_Cjk, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040002D6 RID: 726
		private static readonly IntPtr NativeFieldInfoPtr_Ignorable;

		// Token: 0x040002D7 RID: 727
		private static readonly IntPtr NativeFieldInfoPtr_Category;

		// Token: 0x040002D8 RID: 728
		private static readonly IntPtr NativeFieldInfoPtr_Level1;

		// Token: 0x040002D9 RID: 729
		private static readonly IntPtr NativeFieldInfoPtr_Level2;

		// Token: 0x040002DA RID: 730
		private static readonly IntPtr NativeFieldInfoPtr_Level3;

		// Token: 0x040002DB RID: 731
		private static readonly IntPtr NativeFieldInfoPtr_CjkCHS;

		// Token: 0x040002DC RID: 732
		private static readonly IntPtr NativeFieldInfoPtr_Cjk;
	}
}
