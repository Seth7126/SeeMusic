using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Beebyte.Obfuscator
{
	// Token: 0x020000B9 RID: 185
	public class SuppressLogAttribute : Attribute
	{
		// Token: 0x06000BF8 RID: 3064 RVA: 0x00037564 File Offset: 0x00035764
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SuppressLogAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SuppressLogAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SuppressLogAttribute.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BF9 RID: 3065 RVA: 0x000375B0 File Offset: 0x000357B0
		[CallerCount(27)]
		[CachedScanResults(RefRangeStart = 606072, RefRangeEnd = 606099, XrefRangeStart = 606072, XrefRangeEnd = 606099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SuppressLogAttribute(MessageCode messageCode)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SuppressLogAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref messageCode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SuppressLogAttribute.NativeMethodInfoPtr__ctor_Public_Void_MessageCode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000BFA RID: 3066 RVA: 0x00037610 File Offset: 0x00035810
		// Note: this type is marked as 'beforefieldinit'.
		static SuppressLogAttribute()
		{
			Il2CppClassPointerStore<SuppressLogAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "Beebyte.Obfuscator", "SuppressLogAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SuppressLogAttribute>.NativeClassPtr);
			SuppressLogAttribute.NativeFieldInfoPtr__messageCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SuppressLogAttribute>.NativeClassPtr, "_messageCode");
			SuppressLogAttribute.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SuppressLogAttribute>.NativeClassPtr, 100664509);
			SuppressLogAttribute.NativeMethodInfoPtr__ctor_Public_Void_MessageCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SuppressLogAttribute>.NativeClassPtr, 100664510);
		}

		// Token: 0x06000BFB RID: 3067 RVA: 0x0003717C File Offset: 0x0003537C
		public SuppressLogAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170003F7 RID: 1015
		// (get) Token: 0x06000BFC RID: 3068 RVA: 0x0003767C File Offset: 0x0003587C
		// (set) Token: 0x06000BFD RID: 3069 RVA: 0x000376A4 File Offset: 0x000358A4
		public unsafe MessageCode _messageCode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SuppressLogAttribute.NativeFieldInfoPtr__messageCode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SuppressLogAttribute.NativeFieldInfoPtr__messageCode)) = value;
			}
		}

		// Token: 0x0400085B RID: 2139
		private static readonly IntPtr NativeFieldInfoPtr__messageCode;

		// Token: 0x0400085C RID: 2140
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x0400085D RID: 2141
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_MessageCode_0;
	}
}
