using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;

namespace Il2CppSystem.Text.RegularExpressions
{
	// Token: 0x020000FB RID: 251
	public sealed class RegexTree : Object
	{
		// Token: 0x06000D4A RID: 3402 RVA: 0x000444F4 File Offset: 0x000426F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 577270, XrefRangeEnd = 577276, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RegexTree(RegexNode root, Hashtable caps, Il2CppStructArray<int> capNumList, int capTop, Hashtable capNames, Il2CppStringArray capsList, RegexOptions options)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RegexTree>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(root);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(caps);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(capNumList);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref capTop;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(capNames);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(capsList);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexTree.NativeMethodInfoPtr__ctor_Internal_Void_RegexNode_Hashtable_Il2CppStructArray_1_Int32_Int32_Hashtable_Il2CppStringArray_RegexOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D4B RID: 3403 RVA: 0x000445DC File Offset: 0x000427DC
		// Note: this type is marked as 'beforefieldinit'.
		static RegexTree()
		{
			Il2CppClassPointerStore<RegexTree>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Text.RegularExpressions", "RegexTree");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RegexTree>.NativeClassPtr);
			RegexTree.NativeFieldInfoPtr_Root = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexTree>.NativeClassPtr, "Root");
			RegexTree.NativeFieldInfoPtr_Caps = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexTree>.NativeClassPtr, "Caps");
			RegexTree.NativeFieldInfoPtr_CapNumList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexTree>.NativeClassPtr, "CapNumList");
			RegexTree.NativeFieldInfoPtr_CapTop = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexTree>.NativeClassPtr, "CapTop");
			RegexTree.NativeFieldInfoPtr_CapNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexTree>.NativeClassPtr, "CapNames");
			RegexTree.NativeFieldInfoPtr_CapsList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexTree>.NativeClassPtr, "CapsList");
			RegexTree.NativeFieldInfoPtr_Options = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexTree>.NativeClassPtr, "Options");
			RegexTree.NativeMethodInfoPtr__ctor_Internal_Void_RegexNode_Hashtable_Il2CppStructArray_1_Int32_Int32_Hashtable_Il2CppStringArray_RegexOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexTree>.NativeClassPtr, 100664896);
		}

		// Token: 0x06000D4C RID: 3404 RVA: 0x0000257C File Offset: 0x0000077C
		public RegexTree(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000392 RID: 914
		// (get) Token: 0x06000D4D RID: 3405 RVA: 0x000446AC File Offset: 0x000428AC
		// (set) Token: 0x06000D4E RID: 3406 RVA: 0x000446E0 File Offset: 0x000428E0
		public unsafe RegexNode Root
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexTree.NativeFieldInfoPtr_Root);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RegexNode>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexTree.NativeFieldInfoPtr_Root), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000393 RID: 915
		// (get) Token: 0x06000D4F RID: 3407 RVA: 0x00044708 File Offset: 0x00042908
		// (set) Token: 0x06000D50 RID: 3408 RVA: 0x0004473C File Offset: 0x0004293C
		public unsafe Hashtable Caps
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexTree.NativeFieldInfoPtr_Caps);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexTree.NativeFieldInfoPtr_Caps), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000394 RID: 916
		// (get) Token: 0x06000D51 RID: 3409 RVA: 0x00044764 File Offset: 0x00042964
		// (set) Token: 0x06000D52 RID: 3410 RVA: 0x00044798 File Offset: 0x00042998
		public unsafe Il2CppStructArray<int> CapNumList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexTree.NativeFieldInfoPtr_CapNumList);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexTree.NativeFieldInfoPtr_CapNumList), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000395 RID: 917
		// (get) Token: 0x06000D53 RID: 3411 RVA: 0x000447C0 File Offset: 0x000429C0
		// (set) Token: 0x06000D54 RID: 3412 RVA: 0x000447E8 File Offset: 0x000429E8
		public unsafe int CapTop
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexTree.NativeFieldInfoPtr_CapTop);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexTree.NativeFieldInfoPtr_CapTop)) = value;
			}
		}

		// Token: 0x17000396 RID: 918
		// (get) Token: 0x06000D55 RID: 3413 RVA: 0x0004480C File Offset: 0x00042A0C
		// (set) Token: 0x06000D56 RID: 3414 RVA: 0x00044840 File Offset: 0x00042A40
		public unsafe Hashtable CapNames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexTree.NativeFieldInfoPtr_CapNames);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexTree.NativeFieldInfoPtr_CapNames), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000397 RID: 919
		// (get) Token: 0x06000D57 RID: 3415 RVA: 0x00044868 File Offset: 0x00042A68
		// (set) Token: 0x06000D58 RID: 3416 RVA: 0x0004489C File Offset: 0x00042A9C
		public unsafe Il2CppStringArray CapsList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexTree.NativeFieldInfoPtr_CapsList);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexTree.NativeFieldInfoPtr_CapsList), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000398 RID: 920
		// (get) Token: 0x06000D59 RID: 3417 RVA: 0x000448C4 File Offset: 0x00042AC4
		// (set) Token: 0x06000D5A RID: 3418 RVA: 0x000448EC File Offset: 0x00042AEC
		public unsafe RegexOptions Options
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexTree.NativeFieldInfoPtr_Options);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexTree.NativeFieldInfoPtr_Options)) = value;
			}
		}

		// Token: 0x04000A62 RID: 2658
		private static readonly IntPtr NativeFieldInfoPtr_Root;

		// Token: 0x04000A63 RID: 2659
		private static readonly IntPtr NativeFieldInfoPtr_Caps;

		// Token: 0x04000A64 RID: 2660
		private static readonly IntPtr NativeFieldInfoPtr_CapNumList;

		// Token: 0x04000A65 RID: 2661
		private static readonly IntPtr NativeFieldInfoPtr_CapTop;

		// Token: 0x04000A66 RID: 2662
		private static readonly IntPtr NativeFieldInfoPtr_CapNames;

		// Token: 0x04000A67 RID: 2663
		private static readonly IntPtr NativeFieldInfoPtr_CapsList;

		// Token: 0x04000A68 RID: 2664
		private static readonly IntPtr NativeFieldInfoPtr_Options;

		// Token: 0x04000A69 RID: 2665
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_RegexNode_Hashtable_Il2CppStructArray_1_Int32_Int32_Hashtable_Il2CppStringArray_RegexOptions_0;
	}
}
