using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Net
{
	// Token: 0x0200019C RID: 412
	public static class ValidationHelper : Object
	{
		// Token: 0x060017D2 RID: 6098 RVA: 0x0007AE28 File Offset: 0x00079028
		[CallerCount(0)]
		public unsafe static string MakeStringNull(string stringValue)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(stringValue);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValidationHelper.NativeMethodInfoPtr_MakeStringNull_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060017D3 RID: 6099 RVA: 0x0007AE7C File Offset: 0x0007907C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 591909, RefRangeEnd = 591911, XrefRangeStart = 591909, XrefRangeEnd = 591909, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsBlankString(string stringValue)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(stringValue);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValidationHelper.NativeMethodInfoPtr_IsBlankString_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060017D4 RID: 6100 RVA: 0x0007AED4 File Offset: 0x000790D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 588898, RefRangeEnd = 588899, XrefRangeStart = 588898, XrefRangeEnd = 588899, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ValidateTcpPort(int port)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref port;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValidationHelper.NativeMethodInfoPtr_ValidateTcpPort_Public_Static_Boolean_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060017D5 RID: 6101 RVA: 0x0007AF28 File Offset: 0x00079128
		// Note: this type is marked as 'beforefieldinit'.
		static ValidationHelper()
		{
			Il2CppClassPointerStore<ValidationHelper>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "ValidationHelper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ValidationHelper>.NativeClassPtr);
			ValidationHelper.NativeFieldInfoPtr_EmptyArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValidationHelper>.NativeClassPtr, "EmptyArray");
			ValidationHelper.NativeFieldInfoPtr_InvalidMethodChars = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValidationHelper>.NativeClassPtr, "InvalidMethodChars");
			ValidationHelper.NativeFieldInfoPtr_InvalidParamChars = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValidationHelper>.NativeClassPtr, "InvalidParamChars");
			ValidationHelper.NativeMethodInfoPtr_MakeStringNull_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValidationHelper>.NativeClassPtr, 100666373);
			ValidationHelper.NativeMethodInfoPtr_IsBlankString_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValidationHelper>.NativeClassPtr, 100666374);
			ValidationHelper.NativeMethodInfoPtr_ValidateTcpPort_Public_Static_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValidationHelper>.NativeClassPtr, 100666375);
		}

		// Token: 0x060017D6 RID: 6102 RVA: 0x0000257C File Offset: 0x0000077C
		public ValidationHelper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700071A RID: 1818
		// (get) Token: 0x060017D7 RID: 6103 RVA: 0x0007AFD0 File Offset: 0x000791D0
		// (set) Token: 0x060017D8 RID: 6104 RVA: 0x0007AFFB File Offset: 0x000791FB
		public unsafe static Il2CppStringArray EmptyArray
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ValidationHelper.NativeFieldInfoPtr_EmptyArray, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ValidationHelper.NativeFieldInfoPtr_EmptyArray, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700071B RID: 1819
		// (get) Token: 0x060017D9 RID: 6105 RVA: 0x0007B010 File Offset: 0x00079210
		// (set) Token: 0x060017DA RID: 6106 RVA: 0x0007B03B File Offset: 0x0007923B
		public unsafe static Il2CppStructArray<char> InvalidMethodChars
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ValidationHelper.NativeFieldInfoPtr_InvalidMethodChars, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ValidationHelper.NativeFieldInfoPtr_InvalidMethodChars, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700071C RID: 1820
		// (get) Token: 0x060017DB RID: 6107 RVA: 0x0007B050 File Offset: 0x00079250
		// (set) Token: 0x060017DC RID: 6108 RVA: 0x0007B07B File Offset: 0x0007927B
		public unsafe static Il2CppStructArray<char> InvalidParamChars
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ValidationHelper.NativeFieldInfoPtr_InvalidParamChars, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ValidationHelper.NativeFieldInfoPtr_InvalidParamChars, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040013C7 RID: 5063
		private static readonly IntPtr NativeFieldInfoPtr_EmptyArray;

		// Token: 0x040013C8 RID: 5064
		private static readonly IntPtr NativeFieldInfoPtr_InvalidMethodChars;

		// Token: 0x040013C9 RID: 5065
		private static readonly IntPtr NativeFieldInfoPtr_InvalidParamChars;

		// Token: 0x040013CA RID: 5066
		private static readonly IntPtr NativeMethodInfoPtr_MakeStringNull_Public_Static_String_String_0;

		// Token: 0x040013CB RID: 5067
		private static readonly IntPtr NativeMethodInfoPtr_IsBlankString_Public_Static_Boolean_String_0;

		// Token: 0x040013CC RID: 5068
		private static readonly IntPtr NativeMethodInfoPtr_ValidateTcpPort_Public_Static_Boolean_Int32_0;
	}
}
