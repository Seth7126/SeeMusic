using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.CompilerServices
{
	// Token: 0x0200057B RID: 1403
	[Serializable]
	public sealed class RuntimeCompatibilityAttribute : Attribute
	{
		// Token: 0x06004356 RID: 17238 RVA: 0x0016BE90 File Offset: 0x0016A090
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RuntimeCompatibilityAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RuntimeCompatibilityAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeCompatibilityAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000FFB RID: 4091
		// (set) Token: 0x06004357 RID: 17239 RVA: 0x0016BEDC File Offset: 0x0016A0DC
		public unsafe bool WrapNonExceptionThrows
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeCompatibilityAttribute.NativeMethodInfoPtr_set_WrapNonExceptionThrows_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06004358 RID: 17240 RVA: 0x0016BF30 File Offset: 0x0016A130
		// Note: this type is marked as 'beforefieldinit'.
		static RuntimeCompatibilityAttribute()
		{
			Il2CppClassPointerStore<RuntimeCompatibilityAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.CompilerServices", "RuntimeCompatibilityAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RuntimeCompatibilityAttribute>.NativeClassPtr);
			RuntimeCompatibilityAttribute.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuntimeCompatibilityAttribute>.NativeClassPtr, "<WrapNonExceptionThrows>k__BackingField");
			RuntimeCompatibilityAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeCompatibilityAttribute>.NativeClassPtr, 100672239);
			RuntimeCompatibilityAttribute.NativeMethodInfoPtr_set_WrapNonExceptionThrows_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeCompatibilityAttribute>.NativeClassPtr, 100672240);
		}

		// Token: 0x06004359 RID: 17241 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public RuntimeCompatibilityAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000FFA RID: 4090
		// (get) Token: 0x0600435A RID: 17242 RVA: 0x0016BF9C File Offset: 0x0016A19C
		// (set) Token: 0x0600435B RID: 17243 RVA: 0x0016BFC4 File Offset: 0x0016A1C4
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuntimeCompatibilityAttribute.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuntimeCompatibilityAttribute.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x04003853 RID: 14419
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x04003854 RID: 14420
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04003855 RID: 14421
		private static readonly IntPtr NativeMethodInfoPtr_set_WrapNonExceptionThrows_Public_set_Void_Boolean_0;
	}
}
