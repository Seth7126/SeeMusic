using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x0200005B RID: 91
	public class GUITargetAttribute : Attribute
	{
		// Token: 0x060004D1 RID: 1233 RVA: 0x00016B28 File Offset: 0x00014D28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1088999, XrefRangeEnd = 1089010, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetGUITargetAttrValue(Type klass, string methodName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(klass);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(methodName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUITargetAttribute.NativeMethodInfoPtr_GetGUITargetAttrValue_Private_Static_Int32_Type_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004D2 RID: 1234 RVA: 0x00016B98 File Offset: 0x00014D98
		// Note: this type is marked as 'beforefieldinit'.
		static GUITargetAttribute()
		{
			Il2CppClassPointerStore<GUITargetAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.IMGUIModule.dll", "UnityEngine", "GUITargetAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GUITargetAttribute>.NativeClassPtr);
			GUITargetAttribute.NativeFieldInfoPtr_displayMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUITargetAttribute>.NativeClassPtr, "displayMask");
			GUITargetAttribute.NativeMethodInfoPtr_GetGUITargetAttrValue_Private_Static_Int32_Type_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUITargetAttribute>.NativeClassPtr, 100663775);
		}

		// Token: 0x060004D3 RID: 1235 RVA: 0x000020D4 File Offset: 0x000002D4
		public GUITargetAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x060004D4 RID: 1236 RVA: 0x00016BF0 File Offset: 0x00014DF0
		// (set) Token: 0x060004D5 RID: 1237 RVA: 0x00016C18 File Offset: 0x00014E18
		public unsafe int displayMask
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUITargetAttribute.NativeFieldInfoPtr_displayMask);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUITargetAttribute.NativeFieldInfoPtr_displayMask)) = value;
			}
		}

		// Token: 0x040002CC RID: 716
		private static readonly IntPtr NativeFieldInfoPtr_displayMask;

		// Token: 0x040002CD RID: 717
		private static readonly IntPtr NativeMethodInfoPtr_GetGUITargetAttrValue_Private_Static_Int32_Type_String_0;
	}
}
