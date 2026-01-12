using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x0200003F RID: 63
	public sealed class GUILayoutOption : Object
	{
		// Token: 0x06000301 RID: 769 RVA: 0x0000E3AC File Offset: 0x0000C5AC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 556177, RefRangeEnd = 556179, XrefRangeStart = 556177, XrefRangeEnd = 556179, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GUILayoutOption(GUILayoutOption.Type type, Object value)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GUILayoutOption>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayoutOption.NativeMethodInfoPtr__ctor_Internal_Void_Type_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000302 RID: 770 RVA: 0x0000E424 File Offset: 0x0000C624
		// Note: this type is marked as 'beforefieldinit'.
		static GUILayoutOption()
		{
			Il2CppClassPointerStore<GUILayoutOption>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.IMGUIModule.dll", "UnityEngine", "GUILayoutOption");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GUILayoutOption>.NativeClassPtr);
			GUILayoutOption.NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUILayoutOption>.NativeClassPtr, "type");
			GUILayoutOption.NativeFieldInfoPtr_value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUILayoutOption>.NativeClassPtr, "value");
			GUILayoutOption.NativeMethodInfoPtr__ctor_Internal_Void_Type_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayoutOption>.NativeClassPtr, 100663567);
		}

		// Token: 0x06000303 RID: 771 RVA: 0x000036CA File Offset: 0x000018CA
		public GUILayoutOption(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000304 RID: 772 RVA: 0x0000E490 File Offset: 0x0000C690
		// (set) Token: 0x06000305 RID: 773 RVA: 0x0000E4B8 File Offset: 0x0000C6B8
		public unsafe GUILayoutOption.Type type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayoutOption.NativeFieldInfoPtr_type);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayoutOption.NativeFieldInfoPtr_type)) = value;
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000306 RID: 774 RVA: 0x0000E4DC File Offset: 0x0000C6DC
		// (set) Token: 0x06000307 RID: 775 RVA: 0x0000E510 File Offset: 0x0000C710
		public unsafe Object value
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayoutOption.NativeFieldInfoPtr_value);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayoutOption.NativeFieldInfoPtr_value), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000196 RID: 406
		private static readonly IntPtr NativeFieldInfoPtr_type;

		// Token: 0x04000197 RID: 407
		private static readonly IntPtr NativeFieldInfoPtr_value;

		// Token: 0x04000198 RID: 408
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Type_Object_0;

		// Token: 0x02000040 RID: 64
		public enum Type
		{
			// Token: 0x0400019A RID: 410
			fixedWidth,
			// Token: 0x0400019B RID: 411
			fixedHeight,
			// Token: 0x0400019C RID: 412
			minWidth,
			// Token: 0x0400019D RID: 413
			maxWidth,
			// Token: 0x0400019E RID: 414
			minHeight,
			// Token: 0x0400019F RID: 415
			maxHeight,
			// Token: 0x040001A0 RID: 416
			stretchWidth,
			// Token: 0x040001A1 RID: 417
			stretchHeight,
			// Token: 0x040001A2 RID: 418
			alignStart,
			// Token: 0x040001A3 RID: 419
			alignMiddle,
			// Token: 0x040001A4 RID: 420
			alignEnd,
			// Token: 0x040001A5 RID: 421
			alignJustify,
			// Token: 0x040001A6 RID: 422
			equalSize,
			// Token: 0x040001A7 RID: 423
			spacing
		}
	}
}
