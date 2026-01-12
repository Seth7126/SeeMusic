using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.VFX.Utility
{
	// Token: 0x02000044 RID: 68
	public class VFXPropertyBindingAttribute : PropertyAttribute
	{
		// Token: 0x06000438 RID: 1080 RVA: 0x00013A18 File Offset: 0x00011C18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VFXPropertyBindingAttribute(Il2CppStringArray editorTypes = null)
		{
			if (editorTypes == null)
			{
				editorTypes = new Il2CppStringArray(0L);
			}
			this..ctor(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VFXPropertyBindingAttribute>.NativeClassPtr));
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(editorTypes);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXPropertyBindingAttribute.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000439 RID: 1081 RVA: 0x00013A8F File Offset: 0x00011C8F
		public VFXPropertyBindingAttribute(params string[] editorTypes)
			: this(new Il2CppStringArray(editorTypes))
		{
		}

		// Token: 0x0600043A RID: 1082 RVA: 0x00013AA0 File Offset: 0x00011CA0
		// Note: this type is marked as 'beforefieldinit'.
		static VFXPropertyBindingAttribute()
		{
			Il2CppClassPointerStore<VFXPropertyBindingAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.VisualEffectGraph.Runtime.dll", "UnityEngine.VFX.Utility", "VFXPropertyBindingAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VFXPropertyBindingAttribute>.NativeClassPtr);
			VFXPropertyBindingAttribute.NativeFieldInfoPtr_EditorTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXPropertyBindingAttribute>.NativeClassPtr, "EditorTypes");
			VFXPropertyBindingAttribute.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXPropertyBindingAttribute>.NativeClassPtr, 100663654);
		}

		// Token: 0x0600043B RID: 1083 RVA: 0x00012574 File Offset: 0x00010774
		public VFXPropertyBindingAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x0600043C RID: 1084 RVA: 0x00013AF8 File Offset: 0x00011CF8
		// (set) Token: 0x0600043D RID: 1085 RVA: 0x00013B2C File Offset: 0x00011D2C
		public unsafe Il2CppStringArray EditorTypes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXPropertyBindingAttribute.NativeFieldInfoPtr_EditorTypes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXPropertyBindingAttribute.NativeFieldInfoPtr_EditorTypes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040002C6 RID: 710
		private static readonly IntPtr NativeFieldInfoPtr_EditorTypes;

		// Token: 0x040002C7 RID: 711
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppStringArray_0;
	}
}
