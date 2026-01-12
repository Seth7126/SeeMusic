using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Unity.Services.Core
{
	// Token: 0x02000003 RID: 3
	public class InitializationOptions : Object
	{
		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600000A RID: 10 RVA: 0x00002290 File Offset: 0x00000490
		public unsafe IDictionary<string, Object> Values
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitializationOptions.NativeMethodInfoPtr_get_Values_Internal_get_IDictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary<string, Object>>(intPtr3) : null;
			}
		}

		// Token: 0x0600000B RID: 11 RVA: 0x000022E8 File Offset: 0x000004E8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1185314, RefRangeEnd = 1185316, XrefRangeStart = 1185305, XrefRangeEnd = 1185314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe InitializationOptions()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InitializationOptions>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitializationOptions.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002334 File Offset: 0x00000534
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe InitializationOptions(IDictionary<string, Object> values)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InitializationOptions>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(values);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitializationOptions.NativeMethodInfoPtr__ctor_Internal_Void_IDictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002398 File Offset: 0x00000598
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1185325, RefRangeEnd = 1185326, XrefRangeStart = 1185316, XrefRangeEnd = 1185325, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe InitializationOptions(InitializationOptions source)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InitializationOptions>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitializationOptions.NativeMethodInfoPtr__ctor_Internal_Void_InitializationOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600000E RID: 14 RVA: 0x000023FC File Offset: 0x000005FC
		// Note: this type is marked as 'beforefieldinit'.
		static InitializationOptions()
		{
			Il2CppClassPointerStore<InitializationOptions>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.dll", "Unity.Services.Core", "InitializationOptions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InitializationOptions>.NativeClassPtr);
			InitializationOptions.NativeFieldInfoPtr_field_Private_IDictionary_2_String_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InitializationOptions>.NativeClassPtr, "<Values>k__BackingField");
			InitializationOptions.NativeMethodInfoPtr_get_Values_Internal_get_IDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitializationOptions>.NativeClassPtr, 100663300);
			InitializationOptions.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitializationOptions>.NativeClassPtr, 100663301);
			InitializationOptions.NativeMethodInfoPtr__ctor_Internal_Void_IDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitializationOptions>.NativeClassPtr, 100663302);
			InitializationOptions.NativeMethodInfoPtr__ctor_Internal_Void_InitializationOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitializationOptions>.NativeClassPtr, 100663303);
		}

		// Token: 0x0600000F RID: 15 RVA: 0x000021D8 File Offset: 0x000003D8
		public InitializationOptions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000010 RID: 16 RVA: 0x00002490 File Offset: 0x00000690
		// (set) Token: 0x06000011 RID: 17 RVA: 0x000024C4 File Offset: 0x000006C4
		public unsafe IDictionary<string, Object> field_Private_IDictionary_2_String_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InitializationOptions.NativeFieldInfoPtr_field_Private_IDictionary_2_String_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IDictionary<string, Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InitializationOptions.NativeFieldInfoPtr_field_Private_IDictionary_2_String_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000006 RID: 6
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_IDictionary_2_String_Object_0;

		// Token: 0x04000007 RID: 7
		private static readonly IntPtr NativeMethodInfoPtr_get_Values_Internal_get_IDictionary_2_String_Object_0;

		// Token: 0x04000008 RID: 8
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000009 RID: 9
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_IDictionary_2_String_Object_0;

		// Token: 0x0400000A RID: 10
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_InitializationOptions_0;
	}
}
