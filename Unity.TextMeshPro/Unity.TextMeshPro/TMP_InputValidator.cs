using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

namespace TMPro
{
	// Token: 0x02000068 RID: 104
	[Serializable]
	public class TMP_InputValidator : ScriptableObject
	{
		// Token: 0x060008A5 RID: 2213 RVA: 0x00029160 File Offset: 0x00027360
		[CallerCount(0)]
		public unsafe virtual char Validate(ref string text, ref int pos, char ch)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.ManagedStringToIl2Cpp(text);
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &pos;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ch;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TMP_InputValidator.NativeMethodInfoPtr_Validate_Public_Abstract_Virtual_New_Char_byref_String_byref_Int32_Char_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			text = IL2CPP.Il2CppStringToManaged(intPtr);
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x060008A6 RID: 2214 RVA: 0x00029214 File Offset: 0x00027414
		[CallerCount(19)]
		[CachedScanResults(RefRangeStart = 54210, RefRangeEnd = 54229, XrefRangeStart = 54210, XrefRangeEnd = 54229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TMP_InputValidator()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TMP_InputValidator>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_InputValidator.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060008A7 RID: 2215 RVA: 0x00029260 File Offset: 0x00027460
		// Note: this type is marked as 'beforefieldinit'.
		static TMP_InputValidator()
		{
			Il2CppClassPointerStore<TMP_InputValidator>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.TextMeshPro.dll", "TMPro", "TMP_InputValidator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TMP_InputValidator>.NativeClassPtr);
			TMP_InputValidator.NativeMethodInfoPtr_Validate_Public_Abstract_Virtual_New_Char_byref_String_byref_Int32_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_InputValidator>.NativeClassPtr, 100664196);
			TMP_InputValidator.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_InputValidator>.NativeClassPtr, 100664197);
		}

		// Token: 0x060008A8 RID: 2216 RVA: 0x0000F6D8 File Offset: 0x0000D8D8
		public TMP_InputValidator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400066E RID: 1646
		private static readonly IntPtr NativeMethodInfoPtr_Validate_Public_Abstract_Virtual_New_Char_byref_String_byref_Int32_Char_0;

		// Token: 0x0400066F RID: 1647
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
