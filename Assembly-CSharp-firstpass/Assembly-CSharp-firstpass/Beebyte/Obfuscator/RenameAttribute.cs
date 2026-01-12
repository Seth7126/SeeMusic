using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Beebyte.Obfuscator
{
	// Token: 0x020000B5 RID: 181
	public class RenameAttribute : Attribute
	{
		// Token: 0x06000BE8 RID: 3048 RVA: 0x0003720C File Offset: 0x0003540C
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RenameAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RenameAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenameAttribute.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BE9 RID: 3049 RVA: 0x00037258 File Offset: 0x00035458
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 492325, RefRangeEnd = 492345, XrefRangeStart = 492325, XrefRangeEnd = 492345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RenameAttribute(string target)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RenameAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(target);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenameAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000BEA RID: 3050 RVA: 0x000372BC File Offset: 0x000354BC
		[CallerCount(55)]
		[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetTarget()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenameAttribute.NativeMethodInfoPtr_GetTarget_Public_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000BEB RID: 3051 RVA: 0x00037308 File Offset: 0x00035508
		// Note: this type is marked as 'beforefieldinit'.
		static RenameAttribute()
		{
			Il2CppClassPointerStore<RenameAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "Beebyte.Obfuscator", "RenameAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RenameAttribute>.NativeClassPtr);
			RenameAttribute.NativeFieldInfoPtr_target = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenameAttribute>.NativeClassPtr, "target");
			RenameAttribute.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenameAttribute>.NativeClassPtr, 100664503);
			RenameAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenameAttribute>.NativeClassPtr, 100664504);
			RenameAttribute.NativeMethodInfoPtr_GetTarget_Public_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenameAttribute>.NativeClassPtr, 100664505);
		}

		// Token: 0x06000BEC RID: 3052 RVA: 0x0003717C File Offset: 0x0003537C
		public RenameAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170003F6 RID: 1014
		// (get) Token: 0x06000BED RID: 3053 RVA: 0x00037388 File Offset: 0x00035588
		// (set) Token: 0x06000BEE RID: 3054 RVA: 0x000373B1 File Offset: 0x000355B1
		public unsafe string target
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenameAttribute.NativeFieldInfoPtr_target);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenameAttribute.NativeFieldInfoPtr_target), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04000854 RID: 2132
		private static readonly IntPtr NativeFieldInfoPtr_target;

		// Token: 0x04000855 RID: 2133
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x04000856 RID: 2134
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04000857 RID: 2135
		private static readonly IntPtr NativeMethodInfoPtr_GetTarget_Public_String_0;
	}
}
