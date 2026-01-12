using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Text
{
	// Token: 0x02000372 RID: 882
	public static class EncodingHelper : Object
	{
		// Token: 0x170008BD RID: 2237
		// (get) Token: 0x06002ABD RID: 10941 RVA: 0x000F5C20 File Offset: 0x000F3E20
		public unsafe static Encoding UTF8Unmarked
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 1309972, RefRangeEnd = 1309979, XrefRangeStart = 1309940, XrefRangeEnd = 1309972, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EncodingHelper.NativeMethodInfoPtr_get_UTF8Unmarked_Internal_Static_get_Encoding_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr3) : null;
			}
		}

		// Token: 0x06002ABE RID: 10942 RVA: 0x000F5C68 File Offset: 0x000F3E68
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1309980, RefRangeEnd = 1309981, XrefRangeStart = 1309979, XrefRangeEnd = 1309980, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string InternalCodePage(ref int code_page)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &code_page;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EncodingHelper.NativeMethodInfoPtr_InternalCodePage_Internal_Static_String_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06002ABF RID: 10943 RVA: 0x000F5CB8 File Offset: 0x000F3EB8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1310005, RefRangeEnd = 1310008, XrefRangeStart = 1309981, XrefRangeEnd = 1310005, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Encoding GetDefaultEncoding()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EncodingHelper.NativeMethodInfoPtr_GetDefaultEncoding_Internal_Static_Encoding_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr3) : null;
		}

		// Token: 0x06002AC0 RID: 10944 RVA: 0x000F5D00 File Offset: 0x000F3F00
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1310080, RefRangeEnd = 1310081, XrefRangeStart = 1310008, XrefRangeEnd = 1310080, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object InvokeI18N(string name, Il2CppReferenceArray<Object> args = null)
		{
			if (args == null)
			{
				args = new Il2CppReferenceArray<Object>(0L);
			}
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EncodingHelper.NativeMethodInfoPtr_InvokeI18N_Internal_Static_Object_String_Il2CppReferenceArray_1_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06002AC1 RID: 10945 RVA: 0x000F5D8B File Offset: 0x000F3F8B
		public static Object InvokeI18N(string name, params Object[] args)
		{
			return EncodingHelper.InvokeI18N(name, new Il2CppReferenceArray<Object>(args));
		}

		// Token: 0x06002AC2 RID: 10946 RVA: 0x000F5DA0 File Offset: 0x000F3FA0
		// Note: this type is marked as 'beforefieldinit'.
		static EncodingHelper()
		{
			Il2CppClassPointerStore<EncodingHelper>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Text", "EncodingHelper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EncodingHelper>.NativeClassPtr);
			EncodingHelper.NativeFieldInfoPtr_utf8EncodingWithoutMarkers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncodingHelper>.NativeClassPtr, "utf8EncodingWithoutMarkers");
			EncodingHelper.NativeFieldInfoPtr_lockobj = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncodingHelper>.NativeClassPtr, "lockobj");
			EncodingHelper.NativeFieldInfoPtr_i18nAssembly = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncodingHelper>.NativeClassPtr, "i18nAssembly");
			EncodingHelper.NativeFieldInfoPtr_i18nDisabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EncodingHelper>.NativeClassPtr, "i18nDisabled");
			EncodingHelper.NativeMethodInfoPtr_get_UTF8Unmarked_Internal_Static_get_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncodingHelper>.NativeClassPtr, 100669486);
			EncodingHelper.NativeMethodInfoPtr_InternalCodePage_Internal_Static_String_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncodingHelper>.NativeClassPtr, 100669487);
			EncodingHelper.NativeMethodInfoPtr_GetDefaultEncoding_Internal_Static_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncodingHelper>.NativeClassPtr, 100669488);
			EncodingHelper.NativeMethodInfoPtr_InvokeI18N_Internal_Static_Object_String_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EncodingHelper>.NativeClassPtr, 100669489);
		}

		// Token: 0x06002AC3 RID: 10947 RVA: 0x0000215C File Offset: 0x0000035C
		public EncodingHelper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170008B9 RID: 2233
		// (get) Token: 0x06002AC4 RID: 10948 RVA: 0x000F5E70 File Offset: 0x000F4070
		// (set) Token: 0x06002AC5 RID: 10949 RVA: 0x000F5E9B File Offset: 0x000F409B
		public unsafe static Encoding utf8EncodingWithoutMarkers
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EncodingHelper.NativeFieldInfoPtr_utf8EncodingWithoutMarkers, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EncodingHelper.NativeFieldInfoPtr_utf8EncodingWithoutMarkers, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008BA RID: 2234
		// (get) Token: 0x06002AC6 RID: 10950 RVA: 0x000F5EB0 File Offset: 0x000F40B0
		// (set) Token: 0x06002AC7 RID: 10951 RVA: 0x000F5EDB File Offset: 0x000F40DB
		public unsafe static Object lockobj
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EncodingHelper.NativeFieldInfoPtr_lockobj, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EncodingHelper.NativeFieldInfoPtr_lockobj, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008BB RID: 2235
		// (get) Token: 0x06002AC8 RID: 10952 RVA: 0x000F5EF0 File Offset: 0x000F40F0
		// (set) Token: 0x06002AC9 RID: 10953 RVA: 0x000F5F1B File Offset: 0x000F411B
		public unsafe static Assembly i18nAssembly
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EncodingHelper.NativeFieldInfoPtr_i18nAssembly, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Assembly>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EncodingHelper.NativeFieldInfoPtr_i18nAssembly, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008BC RID: 2236
		// (get) Token: 0x06002ACA RID: 10954 RVA: 0x000F5F30 File Offset: 0x000F4130
		// (set) Token: 0x06002ACB RID: 10955 RVA: 0x000F5F4E File Offset: 0x000F414E
		public unsafe static bool i18nDisabled
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(EncodingHelper.NativeFieldInfoPtr_i18nDisabled, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EncodingHelper.NativeFieldInfoPtr_i18nDisabled, (void*)(&value));
			}
		}

		// Token: 0x04002647 RID: 9799
		private static readonly IntPtr NativeFieldInfoPtr_utf8EncodingWithoutMarkers;

		// Token: 0x04002648 RID: 9800
		private static readonly IntPtr NativeFieldInfoPtr_lockobj;

		// Token: 0x04002649 RID: 9801
		private static readonly IntPtr NativeFieldInfoPtr_i18nAssembly;

		// Token: 0x0400264A RID: 9802
		private static readonly IntPtr NativeFieldInfoPtr_i18nDisabled;

		// Token: 0x0400264B RID: 9803
		private static readonly IntPtr NativeMethodInfoPtr_get_UTF8Unmarked_Internal_Static_get_Encoding_0;

		// Token: 0x0400264C RID: 9804
		private static readonly IntPtr NativeMethodInfoPtr_InternalCodePage_Internal_Static_String_byref_Int32_0;

		// Token: 0x0400264D RID: 9805
		private static readonly IntPtr NativeMethodInfoPtr_GetDefaultEncoding_Internal_Static_Encoding_0;

		// Token: 0x0400264E RID: 9806
		private static readonly IntPtr NativeMethodInfoPtr_InvokeI18N_Internal_Static_Object_String_Il2CppReferenceArray_1_Object_0;
	}
}
