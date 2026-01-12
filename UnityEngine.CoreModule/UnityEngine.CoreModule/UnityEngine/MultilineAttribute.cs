using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine
{
	// Token: 0x0200052B RID: 1323
	public sealed class MultilineAttribute : PropertyAttribute
	{
		// Token: 0x06001B70 RID: 7024 RVA: 0x00055E08 File Offset: 0x00054008
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 777140, XrefRangeEnd = 777141, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MultilineAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MultilineAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MultilineAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001B71 RID: 7025 RVA: 0x00055E54 File Offset: 0x00054054
		// Note: this type is marked as 'beforefieldinit'.
		static MultilineAttribute()
		{
			Il2CppClassPointerStore<MultilineAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "MultilineAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MultilineAttribute>.NativeClassPtr);
			MultilineAttribute.NativeFieldInfoPtr_lines = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MultilineAttribute>.NativeClassPtr, "lines");
			MultilineAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultilineAttribute>.NativeClassPtr, 100665241);
		}

		// Token: 0x06001B72 RID: 7026 RVA: 0x000557B8 File Offset: 0x000539B8
		public MultilineAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170003F7 RID: 1015
		// (get) Token: 0x06001B73 RID: 7027 RVA: 0x00055EAC File Offset: 0x000540AC
		// (set) Token: 0x06001B74 RID: 7028 RVA: 0x00055ED4 File Offset: 0x000540D4
		public unsafe int lines
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MultilineAttribute.NativeFieldInfoPtr_lines);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MultilineAttribute.NativeFieldInfoPtr_lines)) = value;
			}
		}

		// Token: 0x0400113A RID: 4410
		private static readonly IntPtr NativeFieldInfoPtr_lines;

		// Token: 0x0400113B RID: 4411
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
