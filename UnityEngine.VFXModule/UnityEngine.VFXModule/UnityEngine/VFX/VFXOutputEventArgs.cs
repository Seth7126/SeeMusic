using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.VFX
{
	// Token: 0x0200003E RID: 62
	public sealed class VFXOutputEventArgs : ValueType
	{
		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000131 RID: 305 RVA: 0x00004FFC File Offset: 0x000031FC
		public unsafe int nameId
		{
			[CallerCount(132)]
			[CachedScanResults(RefRangeStart = 34294, RefRangeEnd = 34426, XrefRangeStart = 34294, XrefRangeEnd = 34426, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXOutputEventArgs.NativeMethodInfoPtr_get_nameId_Public_get_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000132 RID: 306 RVA: 0x00005054 File Offset: 0x00003254
		public unsafe VFXEventAttribute eventAttribute
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 71316, RefRangeEnd = 71318, XrefRangeStart = 71316, XrefRangeEnd = 71318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXOutputEventArgs.NativeMethodInfoPtr_get_eventAttribute_Public_get_VFXEventAttribute_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VFXEventAttribute>(intPtr3) : null;
			}
		}

		// Token: 0x06000133 RID: 307 RVA: 0x000050B0 File Offset: 0x000032B0
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 496178, RefRangeEnd = 496191, XrefRangeStart = 496178, XrefRangeEnd = 496191, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VFXOutputEventArgs(int nameId, VFXEventAttribute eventAttribute)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VFXOutputEventArgs>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameId;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(eventAttribute);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXOutputEventArgs.NativeMethodInfoPtr__ctor_Public_Void_Int32_VFXEventAttribute_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000134 RID: 308 RVA: 0x0000512C File Offset: 0x0000332C
		// Note: this type is marked as 'beforefieldinit'.
		static VFXOutputEventArgs()
		{
			Il2CppClassPointerStore<VFXOutputEventArgs>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.VFXModule.dll", "UnityEngine.VFX", "VFXOutputEventArgs");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VFXOutputEventArgs>.NativeClassPtr);
			VFXOutputEventArgs.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXOutputEventArgs>.NativeClassPtr, "<nameId>k__BackingField");
			VFXOutputEventArgs.NativeFieldInfoPtr_field_Private_VFXEventAttribute_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXOutputEventArgs>.NativeClassPtr, "<eventAttribute>k__BackingField");
			VFXOutputEventArgs.NativeMethodInfoPtr_get_nameId_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXOutputEventArgs>.NativeClassPtr, 100663364);
			VFXOutputEventArgs.NativeMethodInfoPtr_get_eventAttribute_Public_get_VFXEventAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXOutputEventArgs>.NativeClassPtr, 100663365);
			VFXOutputEventArgs.NativeMethodInfoPtr__ctor_Public_Void_Int32_VFXEventAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXOutputEventArgs>.NativeClassPtr, 100663366);
		}

		// Token: 0x06000135 RID: 309 RVA: 0x000051C0 File Offset: 0x000033C0
		public VFXOutputEventArgs(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000136 RID: 310 RVA: 0x000051C9 File Offset: 0x000033C9
		public VFXOutputEventArgs()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VFXOutputEventArgs>.NativeClassPtr))
		{
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000137 RID: 311 RVA: 0x000051DC File Offset: 0x000033DC
		// (set) Token: 0x06000138 RID: 312 RVA: 0x00005204 File Offset: 0x00003404
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXOutputEventArgs.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXOutputEventArgs.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000139 RID: 313 RVA: 0x00005228 File Offset: 0x00003428
		// (set) Token: 0x0600013A RID: 314 RVA: 0x0000525C File Offset: 0x0000345C
		public unsafe VFXEventAttribute field_Private_VFXEventAttribute_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXOutputEventArgs.NativeFieldInfoPtr_field_Private_VFXEventAttribute_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VFXEventAttribute>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXOutputEventArgs.NativeFieldInfoPtr_field_Private_VFXEventAttribute_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400008A RID: 138
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x0400008B RID: 139
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_VFXEventAttribute_0;

		// Token: 0x0400008C RID: 140
		private static readonly IntPtr NativeMethodInfoPtr_get_nameId_Public_get_Int32_0;

		// Token: 0x0400008D RID: 141
		private static readonly IntPtr NativeMethodInfoPtr_get_eventAttribute_Public_get_VFXEventAttribute_0;

		// Token: 0x0400008E RID: 142
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_VFXEventAttribute_0;
	}
}
