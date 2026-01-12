using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Bindings
{
	// Token: 0x0200000C RID: 12
	public sealed class NativeWritableSelfAttribute : Attribute
	{
		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600004D RID: 77 RVA: 0x00002215 File Offset: 0x00000415
		// (set) Token: 0x06000047 RID: 71 RVA: 0x00002F34 File Offset: 0x00001134
		public unsafe bool WritableSelf
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeWritableSelfAttribute.NativeMethodInfoPtr_set_WritableSelf_Public_Virtual_Final_New_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00002F88 File Offset: 0x00001188
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1180606, XrefRangeEnd = 1180607, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NativeWritableSelfAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NativeWritableSelfAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeWritableSelfAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00002FD4 File Offset: 0x000011D4
		// Note: this type is marked as 'beforefieldinit'.
		static NativeWritableSelfAttribute()
		{
			Il2CppClassPointerStore<NativeWritableSelfAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.SharedInternalsModule.dll", "UnityEngine.Bindings", "NativeWritableSelfAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NativeWritableSelfAttribute>.NativeClassPtr);
			NativeWritableSelfAttribute.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeWritableSelfAttribute>.NativeClassPtr, "<WritableSelf>k__BackingField");
			NativeWritableSelfAttribute.NativeMethodInfoPtr_set_WritableSelf_Public_Virtual_Final_New_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeWritableSelfAttribute>.NativeClassPtr, 100663317);
			NativeWritableSelfAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeWritableSelfAttribute>.NativeClassPtr, 100663318);
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00002160 File Offset: 0x00000360
		public NativeWritableSelfAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600004B RID: 75 RVA: 0x00003040 File Offset: 0x00001240
		// (set) Token: 0x0600004C RID: 76 RVA: 0x00003068 File Offset: 0x00001268
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeWritableSelfAttribute.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeWritableSelfAttribute.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x0400001E RID: 30
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x0400001F RID: 31
		private static readonly IntPtr NativeMethodInfoPtr_set_WritableSelf_Public_Virtual_Final_New_set_Void_Boolean_0;

		// Token: 0x04000020 RID: 32
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
