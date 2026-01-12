using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine
{
	// Token: 0x02000525 RID: 1317
	public class InspectorNameAttribute : PropertyAttribute
	{
		// Token: 0x06001B4F RID: 6991 RVA: 0x000556FC File Offset: 0x000538FC
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 492325, RefRangeEnd = 492345, XrefRangeStart = 492325, XrefRangeEnd = 492345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe InspectorNameAttribute(string displayName)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InspectorNameAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(displayName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InspectorNameAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001B50 RID: 6992 RVA: 0x00055760 File Offset: 0x00053960
		// Note: this type is marked as 'beforefieldinit'.
		static InspectorNameAttribute()
		{
			Il2CppClassPointerStore<InspectorNameAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "InspectorNameAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InspectorNameAttribute>.NativeClassPtr);
			InspectorNameAttribute.NativeFieldInfoPtr_displayName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InspectorNameAttribute>.NativeClassPtr, "displayName");
			InspectorNameAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InspectorNameAttribute>.NativeClassPtr, 100665234);
		}

		// Token: 0x06001B51 RID: 6993 RVA: 0x000557B8 File Offset: 0x000539B8
		public InspectorNameAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170003F0 RID: 1008
		// (get) Token: 0x06001B52 RID: 6994 RVA: 0x000557C4 File Offset: 0x000539C4
		// (set) Token: 0x06001B53 RID: 6995 RVA: 0x000557ED File Offset: 0x000539ED
		public unsafe string displayName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InspectorNameAttribute.NativeFieldInfoPtr_displayName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InspectorNameAttribute.NativeFieldInfoPtr_displayName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x0400112C RID: 4396
		private static readonly IntPtr NativeFieldInfoPtr_displayName;

		// Token: 0x0400112D RID: 4397
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;
	}
}
