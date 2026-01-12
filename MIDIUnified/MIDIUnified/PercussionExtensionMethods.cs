using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace ForieroEngine.MIDIUnified
{
	// Token: 0x020000A7 RID: 167
	public static class PercussionExtensionMethods : Object
	{
		// Token: 0x06000DF3 RID: 3571 RVA: 0x0003F6C8 File Offset: 0x0003D8C8
		[CallerCount(0)]
		public unsafe static bool IsValid(this PercussionEnum percussion)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref percussion;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PercussionExtensionMethods.NativeMethodInfoPtr_IsValid_Public_Static_Boolean_PercussionEnum_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000DF4 RID: 3572 RVA: 0x0003F71C File Offset: 0x0003D91C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 951208, XrefRangeEnd = 951211, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Validate(this PercussionEnum percussion)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref percussion;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PercussionExtensionMethods.NativeMethodInfoPtr_Validate_Public_Static_Void_PercussionEnum_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000DF5 RID: 3573 RVA: 0x0003F764 File Offset: 0x0003D964
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 951211, XrefRangeEnd = 951218, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Name(this PercussionEnum percussion)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref percussion;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PercussionExtensionMethods.NativeMethodInfoPtr_Name_Public_Static_String_PercussionEnum_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000DF6 RID: 3574 RVA: 0x0003F7B4 File Offset: 0x0003D9B4
		// Note: this type is marked as 'beforefieldinit'.
		static PercussionExtensionMethods()
		{
			Il2CppClassPointerStore<PercussionExtensionMethods>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "ForieroEngine.MIDIUnified", "PercussionExtensionMethods");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PercussionExtensionMethods>.NativeClassPtr);
			PercussionExtensionMethods.NativeFieldInfoPtr_PercussionNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PercussionExtensionMethods>.NativeClassPtr, "PercussionNames");
			PercussionExtensionMethods.NativeMethodInfoPtr_IsValid_Public_Static_Boolean_PercussionEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PercussionExtensionMethods>.NativeClassPtr, 100664723);
			PercussionExtensionMethods.NativeMethodInfoPtr_Validate_Public_Static_Void_PercussionEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PercussionExtensionMethods>.NativeClassPtr, 100664724);
			PercussionExtensionMethods.NativeMethodInfoPtr_Name_Public_Static_String_PercussionEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PercussionExtensionMethods>.NativeClassPtr, 100664725);
		}

		// Token: 0x06000DF7 RID: 3575 RVA: 0x000024BB File Offset: 0x000006BB
		public PercussionExtensionMethods(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700045A RID: 1114
		// (get) Token: 0x06000DF8 RID: 3576 RVA: 0x0003F834 File Offset: 0x0003DA34
		// (set) Token: 0x06000DF9 RID: 3577 RVA: 0x0003F85F File Offset: 0x0003DA5F
		public unsafe static Il2CppStringArray PercussionNames
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(PercussionExtensionMethods.NativeFieldInfoPtr_PercussionNames, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PercussionExtensionMethods.NativeFieldInfoPtr_PercussionNames, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000B21 RID: 2849
		private static readonly IntPtr NativeFieldInfoPtr_PercussionNames;

		// Token: 0x04000B22 RID: 2850
		private static readonly IntPtr NativeMethodInfoPtr_IsValid_Public_Static_Boolean_PercussionEnum_0;

		// Token: 0x04000B23 RID: 2851
		private static readonly IntPtr NativeMethodInfoPtr_Validate_Public_Static_Void_PercussionEnum_0;

		// Token: 0x04000B24 RID: 2852
		private static readonly IntPtr NativeMethodInfoPtr_Name_Public_Static_String_PercussionEnum_0;
	}
}
