using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml.Serialization
{
	// Token: 0x020000F9 RID: 249
	public class UnreferencedObjectEventArgs : EventArgs
	{
		// Token: 0x06001501 RID: 5377 RVA: 0x00076BD4 File Offset: 0x00074DD4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 514248, RefRangeEnd = 514249, XrefRangeStart = 514242, XrefRangeEnd = 514248, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnreferencedObjectEventArgs(Object o, string id)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnreferencedObjectEventArgs>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(id);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnreferencedObjectEventArgs.NativeMethodInfoPtr__ctor_Public_Void_Object_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001502 RID: 5378 RVA: 0x00076C50 File Offset: 0x00074E50
		// Note: this type is marked as 'beforefieldinit'.
		static UnreferencedObjectEventArgs()
		{
			Il2CppClassPointerStore<UnreferencedObjectEventArgs>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Serialization", "UnreferencedObjectEventArgs");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnreferencedObjectEventArgs>.NativeClassPtr);
			UnreferencedObjectEventArgs.NativeFieldInfoPtr_o = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnreferencedObjectEventArgs>.NativeClassPtr, "o");
			UnreferencedObjectEventArgs.NativeFieldInfoPtr_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnreferencedObjectEventArgs>.NativeClassPtr, "id");
			UnreferencedObjectEventArgs.NativeMethodInfoPtr__ctor_Public_Void_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnreferencedObjectEventArgs>.NativeClassPtr, 100666355);
		}

		// Token: 0x06001503 RID: 5379 RVA: 0x0005BA4C File Offset: 0x00059C4C
		public UnreferencedObjectEventArgs(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170006B2 RID: 1714
		// (get) Token: 0x06001504 RID: 5380 RVA: 0x00076CBC File Offset: 0x00074EBC
		// (set) Token: 0x06001505 RID: 5381 RVA: 0x00076CF0 File Offset: 0x00074EF0
		public unsafe Object o
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnreferencedObjectEventArgs.NativeFieldInfoPtr_o);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnreferencedObjectEventArgs.NativeFieldInfoPtr_o), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006B3 RID: 1715
		// (get) Token: 0x06001506 RID: 5382 RVA: 0x00076D18 File Offset: 0x00074F18
		// (set) Token: 0x06001507 RID: 5383 RVA: 0x00076D41 File Offset: 0x00074F41
		public unsafe string id
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnreferencedObjectEventArgs.NativeFieldInfoPtr_id);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnreferencedObjectEventArgs.NativeFieldInfoPtr_id), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x040011CD RID: 4557
		private static readonly IntPtr NativeFieldInfoPtr_o;

		// Token: 0x040011CE RID: 4558
		private static readonly IntPtr NativeFieldInfoPtr_id;

		// Token: 0x040011CF RID: 4559
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_String_0;
	}
}
