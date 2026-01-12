using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace Il2CppSystem.Runtime.CompilerServices
{
	// Token: 0x02000322 RID: 802
	public sealed class DynamicAttribute : Attribute
	{
		// Token: 0x060019FC RID: 6652 RVA: 0x00091EE0 File Offset: 0x000900E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 872681, XrefRangeEnd = 872688, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DynamicAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DynamicAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000686 RID: 1670
		// (get) Token: 0x060019FD RID: 6653 RVA: 0x00091F2C File Offset: 0x0009012C
		public unsafe IList<bool> TransformFlags
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 872691, RefRangeEnd = 872692, XrefRangeStart = 872688, XrefRangeEnd = 872691, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicAttribute.NativeMethodInfoPtr_get_TransformFlags_Public_get_IList_1_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IList<bool>>(intPtr3) : null;
			}
		}

		// Token: 0x060019FE RID: 6654 RVA: 0x00091F84 File Offset: 0x00090184
		// Note: this type is marked as 'beforefieldinit'.
		static DynamicAttribute()
		{
			Il2CppClassPointerStore<DynamicAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Runtime.CompilerServices", "DynamicAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DynamicAttribute>.NativeClassPtr);
			DynamicAttribute.NativeFieldInfoPtr__transformFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicAttribute>.NativeClassPtr, "_transformFlags");
			DynamicAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicAttribute>.NativeClassPtr, 100666483);
			DynamicAttribute.NativeMethodInfoPtr_get_TransformFlags_Public_get_IList_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicAttribute>.NativeClassPtr, 100666484);
		}

		// Token: 0x060019FF RID: 6655 RVA: 0x00091FF0 File Offset: 0x000901F0
		public DynamicAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000685 RID: 1669
		// (get) Token: 0x06001A00 RID: 6656 RVA: 0x00091FFC File Offset: 0x000901FC
		// (set) Token: 0x06001A01 RID: 6657 RVA: 0x00092030 File Offset: 0x00090230
		public unsafe Il2CppStructArray<bool> _transformFlags
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicAttribute.NativeFieldInfoPtr__transformFlags);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicAttribute.NativeFieldInfoPtr__transformFlags), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001180 RID: 4480
		private static readonly IntPtr NativeFieldInfoPtr__transformFlags;

		// Token: 0x04001181 RID: 4481
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04001182 RID: 4482
		private static readonly IntPtr NativeMethodInfoPtr_get_TransformFlags_Public_get_IList_1_Boolean_0;
	}
}
