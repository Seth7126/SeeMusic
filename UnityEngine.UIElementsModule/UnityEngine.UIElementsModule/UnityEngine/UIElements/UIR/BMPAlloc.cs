using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x0200032D RID: 813
	[StructLayout(2)]
	public struct BMPAlloc
	{
		// Token: 0x06002AEB RID: 10987 RVA: 0x000C9328 File Offset: 0x000C7528
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 668223, RefRangeEnd = 668226, XrefRangeStart = 668223, XrefRangeEnd = 668223, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(BMPAlloc other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BMPAlloc.NativeMethodInfoPtr_Equals_Public_Boolean_BMPAlloc_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002AEC RID: 10988 RVA: 0x000C937C File Offset: 0x000C757C
		[CallerCount(15)]
		[CachedScanResults(RefRangeStart = 668226, RefRangeEnd = 668241, XrefRangeStart = 668226, XrefRangeEnd = 668226, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsValid()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BMPAlloc.NativeMethodInfoPtr_IsValid_Public_Boolean_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002AED RID: 10989 RVA: 0x000C93C0 File Offset: 0x000C75C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 668241, XrefRangeEnd = 668253, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BMPAlloc.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06002AEE RID: 10990 RVA: 0x000C93FC File Offset: 0x000C75FC
		// Note: this type is marked as 'beforefieldinit'.
		static BMPAlloc()
		{
			Il2CppClassPointerStore<BMPAlloc>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.UIR", "BMPAlloc");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BMPAlloc>.NativeClassPtr);
			BMPAlloc.NativeFieldInfoPtr_Invalid = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BMPAlloc>.NativeClassPtr, "Invalid");
			BMPAlloc.NativeFieldInfoPtr_page = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BMPAlloc>.NativeClassPtr, "page");
			BMPAlloc.NativeFieldInfoPtr_pageLine = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BMPAlloc>.NativeClassPtr, "pageLine");
			BMPAlloc.NativeFieldInfoPtr_bitIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BMPAlloc>.NativeClassPtr, "bitIndex");
			BMPAlloc.NativeFieldInfoPtr_ownedState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BMPAlloc>.NativeClassPtr, "ownedState");
			BMPAlloc.NativeMethodInfoPtr_Equals_Public_Boolean_BMPAlloc_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BMPAlloc>.NativeClassPtr, 100668176);
			BMPAlloc.NativeMethodInfoPtr_IsValid_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BMPAlloc>.NativeClassPtr, 100668177);
			BMPAlloc.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BMPAlloc>.NativeClassPtr, 100668178);
		}

		// Token: 0x06002AEF RID: 10991 RVA: 0x000C94CC File Offset: 0x000C76CC
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<BMPAlloc>.NativeClassPtr, ref this));
		}

		// Token: 0x17000D68 RID: 3432
		// (get) Token: 0x06002AF0 RID: 10992 RVA: 0x000C94E0 File Offset: 0x000C76E0
		// (set) Token: 0x06002AF1 RID: 10993 RVA: 0x000C94FE File Offset: 0x000C76FE
		public unsafe static BMPAlloc Invalid
		{
			get
			{
				BMPAlloc bmpalloc;
				IL2CPP.il2cpp_field_static_get_value(BMPAlloc.NativeFieldInfoPtr_Invalid, (void*)(&bmpalloc));
				return bmpalloc;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BMPAlloc.NativeFieldInfoPtr_Invalid, (void*)(&value));
			}
		}

		// Token: 0x04001DF1 RID: 7665
		private static readonly IntPtr NativeFieldInfoPtr_Invalid;

		// Token: 0x04001DF2 RID: 7666
		private static readonly IntPtr NativeFieldInfoPtr_page;

		// Token: 0x04001DF3 RID: 7667
		private static readonly IntPtr NativeFieldInfoPtr_pageLine;

		// Token: 0x04001DF4 RID: 7668
		private static readonly IntPtr NativeFieldInfoPtr_bitIndex;

		// Token: 0x04001DF5 RID: 7669
		private static readonly IntPtr NativeFieldInfoPtr_ownedState;

		// Token: 0x04001DF6 RID: 7670
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Boolean_BMPAlloc_0;

		// Token: 0x04001DF7 RID: 7671
		private static readonly IntPtr NativeMethodInfoPtr_IsValid_Public_Boolean_0;

		// Token: 0x04001DF8 RID: 7672
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04001DF9 RID: 7673
		[FieldOffset(0)]
		public int page;

		// Token: 0x04001DFA RID: 7674
		[FieldOffset(4)]
		public ushort pageLine;

		// Token: 0x04001DFB RID: 7675
		[FieldOffset(6)]
		public byte bitIndex;

		// Token: 0x04001DFC RID: 7676
		[FieldOffset(7)]
		public OwnedState ownedState;
	}
}
