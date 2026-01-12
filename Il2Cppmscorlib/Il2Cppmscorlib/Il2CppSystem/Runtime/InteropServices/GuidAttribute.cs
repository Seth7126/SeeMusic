using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.InteropServices
{
	// Token: 0x02000536 RID: 1334
	public sealed class GuidAttribute : Attribute
	{
		// Token: 0x06004190 RID: 16784 RVA: 0x00163DE0 File Offset: 0x00161FE0
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 492325, RefRangeEnd = 492345, XrefRangeStart = 492325, XrefRangeEnd = 492345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GuidAttribute(string guid)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GuidAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(guid);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GuidAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004191 RID: 16785 RVA: 0x00163E44 File Offset: 0x00162044
		// Note: this type is marked as 'beforefieldinit'.
		static GuidAttribute()
		{
			Il2CppClassPointerStore<GuidAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.InteropServices", "GuidAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GuidAttribute>.NativeClassPtr);
			GuidAttribute.NativeFieldInfoPtr__val = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GuidAttribute>.NativeClassPtr, "_val");
			GuidAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GuidAttribute>.NativeClassPtr, 100672038);
		}

		// Token: 0x06004192 RID: 16786 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public GuidAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000FA8 RID: 4008
		// (get) Token: 0x06004193 RID: 16787 RVA: 0x00163E9C File Offset: 0x0016209C
		// (set) Token: 0x06004194 RID: 16788 RVA: 0x00163EC5 File Offset: 0x001620C5
		public unsafe string _val
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GuidAttribute.NativeFieldInfoPtr__val);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GuidAttribute.NativeFieldInfoPtr__val), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x0400372D RID: 14125
		private static readonly IntPtr NativeFieldInfoPtr__val;

		// Token: 0x0400372E RID: 14126
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;
	}
}
