using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Threading;

namespace Parse.Core.Internal
{
	// Token: 0x02000137 RID: 311
	public class ObjectSubclassingController : Object
	{
		// Token: 0x06000B91 RID: 2961 RVA: 0x0003C860 File Offset: 0x0003AA60
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1026673, RefRangeEnd = 1026674, XrefRangeStart = 1026645, XrefRangeEnd = 1026673, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectSubclassingController()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ObjectSubclassingController>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSubclassingController.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B92 RID: 2962 RVA: 0x0003C8AC File Offset: 0x0003AAAC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1026685, RefRangeEnd = 1026688, XrefRangeStart = 1026674, XrefRangeEnd = 1026685, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetClassName(Type type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSubclassingController.NativeMethodInfoPtr_GetClassName_Public_Virtual_Final_New_String_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000B93 RID: 2963 RVA: 0x0003C910 File Offset: 0x0003AB10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1026688, XrefRangeEnd = 1026693, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Type GetType(string className)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(className);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSubclassingController.NativeMethodInfoPtr_GetType_Public_Virtual_Final_New_Type_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x06000B94 RID: 2964 RVA: 0x0003C980 File Offset: 0x0003AB80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1026693, XrefRangeEnd = 1026705, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool IsTypeValid(string className, Type type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(className);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSubclassingController.NativeMethodInfoPtr_IsTypeValid_Public_Virtual_Final_New_Boolean_String_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000B95 RID: 2965 RVA: 0x0003CA00 File Offset: 0x0003AC00
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1026745, RefRangeEnd = 1026746, XrefRangeStart = 1026705, XrefRangeEnd = 1026745, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void RegisterSubclass(Type type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSubclassingController.NativeMethodInfoPtr_RegisterSubclass_Public_Virtual_Final_New_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B96 RID: 2966 RVA: 0x0003CA5C File Offset: 0x0003AC5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1026746, XrefRangeEnd = 1026760, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void UnregisterSubclass(Type type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSubclassingController.NativeMethodInfoPtr_UnregisterSubclass_Public_Virtual_Final_New_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B97 RID: 2967 RVA: 0x0003CAB8 File Offset: 0x0003ACB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1026760, XrefRangeEnd = 1026767, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void AddRegisterHook(Type t, Action action)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(action);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSubclassingController.NativeMethodInfoPtr_AddRegisterHook_Public_Virtual_Final_New_Void_Type_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B98 RID: 2968 RVA: 0x0003CB2C File Offset: 0x0003AD2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1026767, XrefRangeEnd = 1026776, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual ParseObject Instantiate(string className)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(className);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSubclassingController.NativeMethodInfoPtr_Instantiate_Public_Virtual_Final_New_ParseObject_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseObject>(intPtr3) : null;
			}
		}

		// Token: 0x06000B99 RID: 2969 RVA: 0x0003CB9C File Offset: 0x0003AD9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1026776, XrefRangeEnd = 1026787, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IDictionary<string, string> GetPropertyMappings(string className)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(className);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSubclassingController.NativeMethodInfoPtr_GetPropertyMappings_Public_Virtual_Final_New_IDictionary_2_String_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary<string, string>>(intPtr3) : null;
			}
		}

		// Token: 0x06000B9A RID: 2970 RVA: 0x0003CC0C File Offset: 0x0003AE0C
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectSubclassingController()
		{
			Il2CppClassPointerStore<ObjectSubclassingController>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Core.Internal", "ObjectSubclassingController");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObjectSubclassingController>.NativeClassPtr);
			ObjectSubclassingController.NativeFieldInfoPtr_parseObjectClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectSubclassingController>.NativeClassPtr, "parseObjectClassName");
			ObjectSubclassingController.NativeFieldInfoPtr_mutex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectSubclassingController>.NativeClassPtr, "mutex");
			ObjectSubclassingController.NativeFieldInfoPtr_registeredSubclasses = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectSubclassingController>.NativeClassPtr, "registeredSubclasses");
			ObjectSubclassingController.NativeFieldInfoPtr_registerActions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectSubclassingController>.NativeClassPtr, "registerActions");
			ObjectSubclassingController.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSubclassingController>.NativeClassPtr, 100664686);
			ObjectSubclassingController.NativeMethodInfoPtr_GetClassName_Public_Virtual_Final_New_String_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSubclassingController>.NativeClassPtr, 100664687);
			ObjectSubclassingController.NativeMethodInfoPtr_GetType_Public_Virtual_Final_New_Type_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSubclassingController>.NativeClassPtr, 100664688);
			ObjectSubclassingController.NativeMethodInfoPtr_IsTypeValid_Public_Virtual_Final_New_Boolean_String_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSubclassingController>.NativeClassPtr, 100664689);
			ObjectSubclassingController.NativeMethodInfoPtr_RegisterSubclass_Public_Virtual_Final_New_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSubclassingController>.NativeClassPtr, 100664690);
			ObjectSubclassingController.NativeMethodInfoPtr_UnregisterSubclass_Public_Virtual_Final_New_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSubclassingController>.NativeClassPtr, 100664691);
			ObjectSubclassingController.NativeMethodInfoPtr_AddRegisterHook_Public_Virtual_Final_New_Void_Type_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSubclassingController>.NativeClassPtr, 100664692);
			ObjectSubclassingController.NativeMethodInfoPtr_Instantiate_Public_Virtual_Final_New_ParseObject_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSubclassingController>.NativeClassPtr, 100664693);
			ObjectSubclassingController.NativeMethodInfoPtr_GetPropertyMappings_Public_Virtual_Final_New_IDictionary_2_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSubclassingController>.NativeClassPtr, 100664694);
		}

		// Token: 0x06000B9B RID: 2971 RVA: 0x00002409 File Offset: 0x00000609
		public ObjectSubclassingController(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000319 RID: 793
		// (get) Token: 0x06000B9C RID: 2972 RVA: 0x0003CD40 File Offset: 0x0003AF40
		// (set) Token: 0x06000B9D RID: 2973 RVA: 0x0003CD60 File Offset: 0x0003AF60
		public unsafe static string parseObjectClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ObjectSubclassingController.NativeFieldInfoPtr_parseObjectClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ObjectSubclassingController.NativeFieldInfoPtr_parseObjectClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x06000B9E RID: 2974 RVA: 0x0003CD78 File Offset: 0x0003AF78
		// (set) Token: 0x06000B9F RID: 2975 RVA: 0x0003CDAC File Offset: 0x0003AFAC
		public unsafe ReaderWriterLockSlim mutex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSubclassingController.NativeFieldInfoPtr_mutex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ReaderWriterLockSlim>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSubclassingController.NativeFieldInfoPtr_mutex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x06000BA0 RID: 2976 RVA: 0x0003CDD4 File Offset: 0x0003AFD4
		// (set) Token: 0x06000BA1 RID: 2977 RVA: 0x0003CE08 File Offset: 0x0003B008
		public unsafe IDictionary<string, ObjectSubclassInfo> registeredSubclasses
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSubclassingController.NativeFieldInfoPtr_registeredSubclasses);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IDictionary<string, ObjectSubclassInfo>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSubclassingController.NativeFieldInfoPtr_registeredSubclasses), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700031C RID: 796
		// (get) Token: 0x06000BA2 RID: 2978 RVA: 0x0003CE30 File Offset: 0x0003B030
		// (set) Token: 0x06000BA3 RID: 2979 RVA: 0x0003CE64 File Offset: 0x0003B064
		public unsafe Dictionary<string, Action> registerActions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSubclassingController.NativeFieldInfoPtr_registerActions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Action>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSubclassingController.NativeFieldInfoPtr_registerActions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040007D3 RID: 2003
		private static readonly IntPtr NativeFieldInfoPtr_parseObjectClassName;

		// Token: 0x040007D4 RID: 2004
		private static readonly IntPtr NativeFieldInfoPtr_mutex;

		// Token: 0x040007D5 RID: 2005
		private static readonly IntPtr NativeFieldInfoPtr_registeredSubclasses;

		// Token: 0x040007D6 RID: 2006
		private static readonly IntPtr NativeFieldInfoPtr_registerActions;

		// Token: 0x040007D7 RID: 2007
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040007D8 RID: 2008
		private static readonly IntPtr NativeMethodInfoPtr_GetClassName_Public_Virtual_Final_New_String_Type_0;

		// Token: 0x040007D9 RID: 2009
		private static readonly IntPtr NativeMethodInfoPtr_GetType_Public_Virtual_Final_New_Type_String_0;

		// Token: 0x040007DA RID: 2010
		private static readonly IntPtr NativeMethodInfoPtr_IsTypeValid_Public_Virtual_Final_New_Boolean_String_Type_0;

		// Token: 0x040007DB RID: 2011
		private static readonly IntPtr NativeMethodInfoPtr_RegisterSubclass_Public_Virtual_Final_New_Void_Type_0;

		// Token: 0x040007DC RID: 2012
		private static readonly IntPtr NativeMethodInfoPtr_UnregisterSubclass_Public_Virtual_Final_New_Void_Type_0;

		// Token: 0x040007DD RID: 2013
		private static readonly IntPtr NativeMethodInfoPtr_AddRegisterHook_Public_Virtual_Final_New_Void_Type_Action_0;

		// Token: 0x040007DE RID: 2014
		private static readonly IntPtr NativeMethodInfoPtr_Instantiate_Public_Virtual_Final_New_ParseObject_String_0;

		// Token: 0x040007DF RID: 2015
		private static readonly IntPtr NativeMethodInfoPtr_GetPropertyMappings_Public_Virtual_Final_New_IDictionary_2_String_String_String_0;
	}
}
