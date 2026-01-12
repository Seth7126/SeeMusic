using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.InteropServices
{
	// Token: 0x02000527 RID: 1319
	public sealed class NativeCallableAttribute : Attribute
	{
		// Token: 0x06004156 RID: 16726 RVA: 0x0016309C File Offset: 0x0016129C
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NativeCallableAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NativeCallableAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeCallableAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004157 RID: 16727 RVA: 0x001630E8 File Offset: 0x001612E8
		// Note: this type is marked as 'beforefieldinit'.
		static NativeCallableAttribute()
		{
			Il2CppClassPointerStore<NativeCallableAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.InteropServices", "NativeCallableAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NativeCallableAttribute>.NativeClassPtr);
			NativeCallableAttribute.NativeFieldInfoPtr_CallingConvention = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeCallableAttribute>.NativeClassPtr, "CallingConvention");
			NativeCallableAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeCallableAttribute>.NativeClassPtr, 100672019);
		}

		// Token: 0x06004158 RID: 16728 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public NativeCallableAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000F9F RID: 3999
		// (get) Token: 0x06004159 RID: 16729 RVA: 0x00163140 File Offset: 0x00161340
		// (set) Token: 0x0600415A RID: 16730 RVA: 0x00163168 File Offset: 0x00161368
		public unsafe CallingConvention CallingConvention
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeCallableAttribute.NativeFieldInfoPtr_CallingConvention);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeCallableAttribute.NativeFieldInfoPtr_CallingConvention)) = value;
			}
		}

		// Token: 0x040036B5 RID: 14005
		private static readonly IntPtr NativeFieldInfoPtr_CallingConvention;

		// Token: 0x040036B6 RID: 14006
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
