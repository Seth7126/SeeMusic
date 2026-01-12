using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.Serialization
{
	// Token: 0x020004D0 RID: 1232
	public sealed class OptionalFieldAttribute : Attribute
	{
		// Token: 0x06003BD3 RID: 15315 RVA: 0x00149A64 File Offset: 0x00147C64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1328425, XrefRangeEnd = 1328426, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe OptionalFieldAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OptionalFieldAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionalFieldAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000DE1 RID: 3553
		// (set) Token: 0x06003BD4 RID: 15316 RVA: 0x00149AB0 File Offset: 0x00147CB0
		public unsafe int VersionAdded
		{
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionalFieldAttribute.NativeMethodInfoPtr_set_VersionAdded_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06003BD5 RID: 15317 RVA: 0x00149B04 File Offset: 0x00147D04
		// Note: this type is marked as 'beforefieldinit'.
		static OptionalFieldAttribute()
		{
			Il2CppClassPointerStore<OptionalFieldAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Serialization", "OptionalFieldAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OptionalFieldAttribute>.NativeClassPtr);
			OptionalFieldAttribute.NativeFieldInfoPtr_versionAdded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionalFieldAttribute>.NativeClassPtr, "versionAdded");
			OptionalFieldAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionalFieldAttribute>.NativeClassPtr, 100671546);
			OptionalFieldAttribute.NativeMethodInfoPtr_set_VersionAdded_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionalFieldAttribute>.NativeClassPtr, 100671547);
		}

		// Token: 0x06003BD6 RID: 15318 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public OptionalFieldAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000DE0 RID: 3552
		// (get) Token: 0x06003BD7 RID: 15319 RVA: 0x00149B70 File Offset: 0x00147D70
		// (set) Token: 0x06003BD8 RID: 15320 RVA: 0x00149B98 File Offset: 0x00147D98
		public unsafe int versionAdded
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionalFieldAttribute.NativeFieldInfoPtr_versionAdded);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionalFieldAttribute.NativeFieldInfoPtr_versionAdded)) = value;
			}
		}

		// Token: 0x040032A3 RID: 12963
		private static readonly IntPtr NativeFieldInfoPtr_versionAdded;

		// Token: 0x040032A4 RID: 12964
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040032A5 RID: 12965
		private static readonly IntPtr NativeMethodInfoPtr_set_VersionAdded_Public_set_Void_Int32_0;
	}
}
