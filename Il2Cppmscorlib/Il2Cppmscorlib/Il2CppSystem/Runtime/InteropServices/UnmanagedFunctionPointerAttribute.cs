using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.InteropServices
{
	// Token: 0x0200052C RID: 1324
	public sealed class UnmanagedFunctionPointerAttribute : Attribute
	{
		// Token: 0x06004174 RID: 16756 RVA: 0x00163834 File Offset: 0x00161A34
		[CallerCount(27)]
		[CachedScanResults(RefRangeStart = 606072, RefRangeEnd = 606099, XrefRangeStart = 606072, XrefRangeEnd = 606099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnmanagedFunctionPointerAttribute(CallingConvention callingConvention)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnmanagedFunctionPointerAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref callingConvention;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnmanagedFunctionPointerAttribute.NativeMethodInfoPtr__ctor_Public_Void_CallingConvention_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004175 RID: 16757 RVA: 0x00163894 File Offset: 0x00161A94
		// Note: this type is marked as 'beforefieldinit'.
		static UnmanagedFunctionPointerAttribute()
		{
			Il2CppClassPointerStore<UnmanagedFunctionPointerAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.InteropServices", "UnmanagedFunctionPointerAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnmanagedFunctionPointerAttribute>.NativeClassPtr);
			UnmanagedFunctionPointerAttribute.NativeFieldInfoPtr_m_callingConvention = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnmanagedFunctionPointerAttribute>.NativeClassPtr, "m_callingConvention");
			UnmanagedFunctionPointerAttribute.NativeMethodInfoPtr__ctor_Public_Void_CallingConvention_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnmanagedFunctionPointerAttribute>.NativeClassPtr, 100672032);
		}

		// Token: 0x06004176 RID: 16758 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public UnmanagedFunctionPointerAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000FA3 RID: 4003
		// (get) Token: 0x06004177 RID: 16759 RVA: 0x001638EC File Offset: 0x00161AEC
		// (set) Token: 0x06004178 RID: 16760 RVA: 0x00163914 File Offset: 0x00161B14
		public unsafe CallingConvention m_callingConvention
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnmanagedFunctionPointerAttribute.NativeFieldInfoPtr_m_callingConvention);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnmanagedFunctionPointerAttribute.NativeFieldInfoPtr_m_callingConvention)) = value;
			}
		}

		// Token: 0x040036C5 RID: 14021
		private static readonly IntPtr NativeFieldInfoPtr_m_callingConvention;

		// Token: 0x040036C6 RID: 14022
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_CallingConvention_0;
	}
}
