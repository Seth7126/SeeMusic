using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.CompilerServices
{
	// Token: 0x02000582 RID: 1410
	public sealed class TypeForwardedFromAttribute : Attribute
	{
		// Token: 0x06004379 RID: 17273 RVA: 0x0016C70C File Offset: 0x0016A90C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1336303, XrefRangeEnd = 1336313, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TypeForwardedFromAttribute(string assemblyFullName)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TypeForwardedFromAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(assemblyFullName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeForwardedFromAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17001003 RID: 4099
		// (get) Token: 0x0600437A RID: 17274 RVA: 0x0016C770 File Offset: 0x0016A970
		public unsafe string AssemblyFullName
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeForwardedFromAttribute.NativeMethodInfoPtr_get_AssemblyFullName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600437B RID: 17275 RVA: 0x0016C7BC File Offset: 0x0016A9BC
		// Note: this type is marked as 'beforefieldinit'.
		static TypeForwardedFromAttribute()
		{
			Il2CppClassPointerStore<TypeForwardedFromAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.CompilerServices", "TypeForwardedFromAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TypeForwardedFromAttribute>.NativeClassPtr);
			TypeForwardedFromAttribute.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeForwardedFromAttribute>.NativeClassPtr, "<AssemblyFullName>k__BackingField");
			TypeForwardedFromAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeForwardedFromAttribute>.NativeClassPtr, 100672252);
			TypeForwardedFromAttribute.NativeMethodInfoPtr_get_AssemblyFullName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeForwardedFromAttribute>.NativeClassPtr, 100672253);
		}

		// Token: 0x0600437C RID: 17276 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public TypeForwardedFromAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001002 RID: 4098
		// (get) Token: 0x0600437D RID: 17277 RVA: 0x0016C828 File Offset: 0x0016AA28
		// (set) Token: 0x0600437E RID: 17278 RVA: 0x0016C851 File Offset: 0x0016AA51
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeForwardedFromAttribute.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeForwardedFromAttribute.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04003864 RID: 14436
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x04003865 RID: 14437
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04003866 RID: 14438
		private static readonly IntPtr NativeMethodInfoPtr_get_AssemblyFullName_Public_get_String_0;
	}
}
