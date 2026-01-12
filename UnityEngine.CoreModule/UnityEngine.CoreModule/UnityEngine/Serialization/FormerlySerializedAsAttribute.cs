using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Serialization
{
	// Token: 0x0200073B RID: 1851
	public class FormerlySerializedAsAttribute : Attribute
	{
		// Token: 0x06002731 RID: 10033 RVA: 0x0007E00C File Offset: 0x0007C20C
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 492325, RefRangeEnd = 492345, XrefRangeStart = 492325, XrefRangeEnd = 492345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FormerlySerializedAsAttribute(string oldName)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FormerlySerializedAsAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(oldName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FormerlySerializedAsAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002732 RID: 10034 RVA: 0x0007E070 File Offset: 0x0007C270
		// Note: this type is marked as 'beforefieldinit'.
		static FormerlySerializedAsAttribute()
		{
			Il2CppClassPointerStore<FormerlySerializedAsAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Serialization", "FormerlySerializedAsAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FormerlySerializedAsAttribute>.NativeClassPtr);
			FormerlySerializedAsAttribute.NativeFieldInfoPtr_m_oldName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FormerlySerializedAsAttribute>.NativeClassPtr, "m_oldName");
			FormerlySerializedAsAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FormerlySerializedAsAttribute>.NativeClassPtr, 100666227);
		}

		// Token: 0x06002733 RID: 10035 RVA: 0x000020D4 File Offset: 0x000002D4
		public FormerlySerializedAsAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170005DD RID: 1501
		// (get) Token: 0x06002734 RID: 10036 RVA: 0x0007E0C8 File Offset: 0x0007C2C8
		// (set) Token: 0x06002735 RID: 10037 RVA: 0x0007E0F1 File Offset: 0x0007C2F1
		public unsafe string m_oldName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FormerlySerializedAsAttribute.NativeFieldInfoPtr_m_oldName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FormerlySerializedAsAttribute.NativeFieldInfoPtr_m_oldName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170005DE RID: 1502
		// (get) Token: 0x06002736 RID: 10038 RVA: 0x0007E118 File Offset: 0x0007C318
		public string oldName
		{
			get
			{
				return this.m_oldName;
			}
		}

		// Token: 0x040017C0 RID: 6080
		private static readonly IntPtr NativeFieldInfoPtr_m_oldName;

		// Token: 0x040017C1 RID: 6081
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;
	}
}
