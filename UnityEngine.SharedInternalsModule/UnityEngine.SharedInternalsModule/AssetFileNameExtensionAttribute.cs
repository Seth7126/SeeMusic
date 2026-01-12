using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine
{
	// Token: 0x02000002 RID: 2
	public sealed class AssetFileNameExtensionAttribute : Attribute
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 577527, RefRangeEnd = 577530, XrefRangeStart = 577527, XrefRangeEnd = 577530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AssetFileNameExtensionAttribute(string preferredExtension, Il2CppStringArray otherExtensions = null)
		{
			if (otherExtensions == null)
			{
				otherExtensions = new Il2CppStringArray(0L);
			}
			this..ctor(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AssetFileNameExtensionAttribute>.NativeClassPtr));
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(preferredExtension);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(otherExtensions);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AssetFileNameExtensionAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000002 RID: 2 RVA: 0x000020DF File Offset: 0x000002DF
		public AssetFileNameExtensionAttribute(string preferredExtension, params string[] otherExtensions)
			: this(preferredExtension, new Il2CppStringArray(otherExtensions))
		{
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000020F4 File Offset: 0x000002F4
		// Note: this type is marked as 'beforefieldinit'.
		static AssetFileNameExtensionAttribute()
		{
			Il2CppClassPointerStore<AssetFileNameExtensionAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.SharedInternalsModule.dll", "UnityEngine", "AssetFileNameExtensionAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AssetFileNameExtensionAttribute>.NativeClassPtr);
			AssetFileNameExtensionAttribute.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AssetFileNameExtensionAttribute>.NativeClassPtr, "<preferredExtension>k__BackingField");
			AssetFileNameExtensionAttribute.NativeFieldInfoPtr_field_Private_IEnumerable_1_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AssetFileNameExtensionAttribute>.NativeClassPtr, "<otherExtensions>k__BackingField");
			AssetFileNameExtensionAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AssetFileNameExtensionAttribute>.NativeClassPtr, 100663297);
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002160 File Offset: 0x00000360
		public AssetFileNameExtensionAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000005 RID: 5 RVA: 0x0000216C File Offset: 0x0000036C
		// (set) Token: 0x06000006 RID: 6 RVA: 0x00002195 File Offset: 0x00000395
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AssetFileNameExtensionAttribute.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AssetFileNameExtensionAttribute.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000007 RID: 7 RVA: 0x000021BC File Offset: 0x000003BC
		// (set) Token: 0x06000008 RID: 8 RVA: 0x000021F0 File Offset: 0x000003F0
		public unsafe IEnumerable<string> field_Private_IEnumerable_1_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AssetFileNameExtensionAttribute.NativeFieldInfoPtr_field_Private_IEnumerable_1_String_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AssetFileNameExtensionAttribute.NativeFieldInfoPtr_field_Private_IEnumerable_1_String_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000009 RID: 9 RVA: 0x00002215 File Offset: 0x00000415
		public string preferredExtension
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600000A RID: 10 RVA: 0x00002215 File Offset: 0x00000415
		public IEnumerable<string> otherExtensions
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x04000001 RID: 1
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x04000002 RID: 2
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_IEnumerable_1_String_0;

		// Token: 0x04000003 RID: 3
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Il2CppStringArray_0;
	}
}
