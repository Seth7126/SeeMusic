using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem
{
	// Token: 0x020000CE RID: 206
	[Serializable]
	public sealed class CLSCompliantAttribute : Attribute
	{
		// Token: 0x0600090A RID: 2314 RVA: 0x00036238 File Offset: 0x00034438
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CLSCompliantAttribute(bool isCompliant)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CLSCompliantAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref isCompliant;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CLSCompliantAttribute.NativeMethodInfoPtr__ctor_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600090B RID: 2315 RVA: 0x00036298 File Offset: 0x00034498
		// Note: this type is marked as 'beforefieldinit'.
		static CLSCompliantAttribute()
		{
			Il2CppClassPointerStore<CLSCompliantAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "CLSCompliantAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CLSCompliantAttribute>.NativeClassPtr);
			CLSCompliantAttribute.NativeFieldInfoPtr__compliant = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CLSCompliantAttribute>.NativeClassPtr, "_compliant");
			CLSCompliantAttribute.NativeMethodInfoPtr__ctor_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CLSCompliantAttribute>.NativeClassPtr, 100664533);
		}

		// Token: 0x0600090C RID: 2316 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public CLSCompliantAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x0600090D RID: 2317 RVA: 0x000362F0 File Offset: 0x000344F0
		// (set) Token: 0x0600090E RID: 2318 RVA: 0x00036318 File Offset: 0x00034518
		public unsafe bool _compliant
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CLSCompliantAttribute.NativeFieldInfoPtr__compliant);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CLSCompliantAttribute.NativeFieldInfoPtr__compliant)) = value;
			}
		}

		// Token: 0x04000828 RID: 2088
		private static readonly IntPtr NativeFieldInfoPtr__compliant;

		// Token: 0x04000829 RID: 2089
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_0;
	}
}
