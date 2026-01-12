using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml
{
	// Token: 0x0200003B RID: 59
	public class TernaryTreeReadOnly : Object
	{
		// Token: 0x0600036B RID: 875 RVA: 0x000132AC File Offset: 0x000114AC
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TernaryTreeReadOnly(Il2CppStructArray<byte> nodeBuffer)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TernaryTreeReadOnly>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(nodeBuffer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TernaryTreeReadOnly.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600036C RID: 876 RVA: 0x00013310 File Offset: 0x00011510
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 494924, RefRangeEnd = 494927, XrefRangeStart = 494918, XrefRangeEnd = 494924, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe byte FindCaseInsensitiveString(string stringToFind)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(stringToFind);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TernaryTreeReadOnly.NativeMethodInfoPtr_FindCaseInsensitiveString_Public_Byte_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600036D RID: 877 RVA: 0x00013378 File Offset: 0x00011578
		// Note: this type is marked as 'beforefieldinit'.
		static TernaryTreeReadOnly()
		{
			Il2CppClassPointerStore<TernaryTreeReadOnly>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml", "TernaryTreeReadOnly");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TernaryTreeReadOnly>.NativeClassPtr);
			TernaryTreeReadOnly.NativeFieldInfoPtr_nodeBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TernaryTreeReadOnly>.NativeClassPtr, "nodeBuffer");
			TernaryTreeReadOnly.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TernaryTreeReadOnly>.NativeClassPtr, 100663714);
			TernaryTreeReadOnly.NativeMethodInfoPtr_FindCaseInsensitiveString_Public_Byte_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TernaryTreeReadOnly>.NativeClassPtr, 100663715);
		}

		// Token: 0x0600036E RID: 878 RVA: 0x000021EC File Offset: 0x000003EC
		public TernaryTreeReadOnly(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x0600036F RID: 879 RVA: 0x000133E4 File Offset: 0x000115E4
		// (set) Token: 0x06000370 RID: 880 RVA: 0x00013418 File Offset: 0x00011618
		public unsafe Il2CppStructArray<byte> nodeBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TernaryTreeReadOnly.NativeFieldInfoPtr_nodeBuffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TernaryTreeReadOnly.NativeFieldInfoPtr_nodeBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040002D4 RID: 724
		private static readonly IntPtr NativeFieldInfoPtr_nodeBuffer;

		// Token: 0x040002D5 RID: 725
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_0;

		// Token: 0x040002D6 RID: 726
		private static readonly IntPtr NativeMethodInfoPtr_FindCaseInsensitiveString_Public_Byte_String_0;
	}
}
