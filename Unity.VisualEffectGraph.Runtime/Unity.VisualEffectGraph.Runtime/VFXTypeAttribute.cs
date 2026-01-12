using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.VFX
{
	// Token: 0x0200000F RID: 15
	public class VFXTypeAttribute : Attribute
	{
		// Token: 0x0600007F RID: 127 RVA: 0x00003F90 File Offset: 0x00002190
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 869100, RefRangeEnd = 869104, XrefRangeStart = 869100, XrefRangeEnd = 869104, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VFXTypeAttribute(VFXTypeAttribute.Usage usages = VFXTypeAttribute.Usage.Default, string name = null)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VFXTypeAttribute>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref usages;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXTypeAttribute.NativeMethodInfoPtr__ctor_Public_Void_Usage_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000080 RID: 128 RVA: 0x00004008 File Offset: 0x00002208
		// (set) Token: 0x06000081 RID: 129 RVA: 0x00004058 File Offset: 0x00002258
		public unsafe VFXTypeAttribute.Usage usages
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXTypeAttribute.NativeMethodInfoPtr_get_usages_Internal_get_Usage_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 277378, RefRangeEnd = 277382, XrefRangeStart = 277378, XrefRangeEnd = 277382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXTypeAttribute.NativeMethodInfoPtr_set_usages_Private_set_Void_Usage_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000082 RID: 130 RVA: 0x000040AC File Offset: 0x000022AC
		// (set) Token: 0x06000083 RID: 131 RVA: 0x000040F8 File Offset: 0x000022F8
		public unsafe string name
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXTypeAttribute.NativeMethodInfoPtr_get_name_Internal_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXTypeAttribute.NativeMethodInfoPtr_set_name_Private_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00004154 File Offset: 0x00002354
		// Note: this type is marked as 'beforefieldinit'.
		static VFXTypeAttribute()
		{
			Il2CppClassPointerStore<VFXTypeAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.VisualEffectGraph.Runtime.dll", "UnityEngine.VFX", "VFXTypeAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VFXTypeAttribute>.NativeClassPtr);
			VFXTypeAttribute.NativeFieldInfoPtr_field_Private_Usage_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXTypeAttribute>.NativeClassPtr, "<usages>k__BackingField");
			VFXTypeAttribute.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXTypeAttribute>.NativeClassPtr, "<name>k__BackingField");
			VFXTypeAttribute.NativeMethodInfoPtr__ctor_Public_Void_Usage_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXTypeAttribute>.NativeClassPtr, 100663334);
			VFXTypeAttribute.NativeMethodInfoPtr_get_usages_Internal_get_Usage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXTypeAttribute>.NativeClassPtr, 100663335);
			VFXTypeAttribute.NativeMethodInfoPtr_set_usages_Private_set_Void_Usage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXTypeAttribute>.NativeClassPtr, 100663336);
			VFXTypeAttribute.NativeMethodInfoPtr_get_name_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXTypeAttribute>.NativeClassPtr, 100663337);
			VFXTypeAttribute.NativeMethodInfoPtr_set_name_Private_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXTypeAttribute>.NativeClassPtr, 100663338);
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00004210 File Offset: 0x00002410
		public VFXTypeAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000086 RID: 134 RVA: 0x0000421C File Offset: 0x0000241C
		// (set) Token: 0x06000087 RID: 135 RVA: 0x00004244 File Offset: 0x00002444
		public unsafe VFXTypeAttribute.Usage field_Private_Usage_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXTypeAttribute.NativeFieldInfoPtr_field_Private_Usage_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXTypeAttribute.NativeFieldInfoPtr_field_Private_Usage_0)) = value;
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000088 RID: 136 RVA: 0x00004268 File Offset: 0x00002468
		// (set) Token: 0x06000089 RID: 137 RVA: 0x00004291 File Offset: 0x00002491
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXTypeAttribute.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXTypeAttribute.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x0400004C RID: 76
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Usage_0;

		// Token: 0x0400004D RID: 77
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x0400004E RID: 78
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Usage_String_0;

		// Token: 0x0400004F RID: 79
		private static readonly IntPtr NativeMethodInfoPtr_get_usages_Internal_get_Usage_0;

		// Token: 0x04000050 RID: 80
		private static readonly IntPtr NativeMethodInfoPtr_set_usages_Private_set_Void_Usage_0;

		// Token: 0x04000051 RID: 81
		private static readonly IntPtr NativeMethodInfoPtr_get_name_Internal_get_String_0;

		// Token: 0x04000052 RID: 82
		private static readonly IntPtr NativeMethodInfoPtr_set_name_Private_set_Void_String_0;

		// Token: 0x02000010 RID: 16
		[Flags]
		public enum Usage
		{
			// Token: 0x04000054 RID: 84
			Default = 1,
			// Token: 0x04000055 RID: 85
			GraphicsBuffer = 2,
			// Token: 0x04000056 RID: 86
			ExcludeFromProperty = 4
		}
	}
}
