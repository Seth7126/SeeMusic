using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

namespace Newtonsoft.Json
{
	// Token: 0x02000021 RID: 33
	public class JsonNameTable : Object
	{
		// Token: 0x060000AF RID: 175 RVA: 0x000050F8 File Offset: 0x000032F8
		[CallerCount(0)]
		public unsafe virtual string Get(Il2CppStructArray<char> key, int start, int length)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonNameTable.NativeMethodInfoPtr_Get_Public_Abstract_Virtual_New_String_Il2CppStructArray_1_Char_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x0000518C File Offset: 0x0000338C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JsonNameTable()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonNameTable>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonNameTable.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x000051D8 File Offset: 0x000033D8
		// Note: this type is marked as 'beforefieldinit'.
		static JsonNameTable()
		{
			Il2CppClassPointerStore<JsonNameTable>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json", "JsonNameTable");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonNameTable>.NativeClassPtr);
			JsonNameTable.NativeMethodInfoPtr_Get_Public_Abstract_Virtual_New_String_Il2CppStructArray_1_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonNameTable>.NativeClassPtr, 100663366);
			JsonNameTable.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonNameTable>.NativeClassPtr, 100663367);
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00002B3B File Offset: 0x00000D3B
		public JsonNameTable(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000083 RID: 131
		private static readonly IntPtr NativeMethodInfoPtr_Get_Public_Abstract_Virtual_New_String_Il2CppStructArray_1_Char_Int32_Int32_0;

		// Token: 0x04000084 RID: 132
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
