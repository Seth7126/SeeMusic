using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x0200001A RID: 26
	public class AndroidReflection : Object
	{
		// Token: 0x06000081 RID: 129 RVA: 0x00004C10 File Offset: 0x00002E10
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1149281, RefRangeEnd = 1149288, XrefRangeStart = 1149279, XrefRangeEnd = 1149281, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsPrimitive(Type t)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndroidReflection.NativeMethodInfoPtr_IsPrimitive_Public_Static_Boolean_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00004C68 File Offset: 0x00002E68
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1117505, RefRangeEnd = 1117511, XrefRangeStart = 1117505, XrefRangeEnd = 1117511, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsAssignableFrom(Type t, Type from)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(from);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndroidReflection.NativeMethodInfoPtr_IsAssignableFrom_Public_Static_Boolean_Type_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00004CD8 File Offset: 0x00002ED8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1149288, XrefRangeEnd = 1149293, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr GetStaticMethodID(string clazz, string methodName, string signature)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(clazz);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(methodName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(signature);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndroidReflection.NativeMethodInfoPtr_GetStaticMethodID_Private_Static_IntPtr_String_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00004D60 File Offset: 0x00002F60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1149293, XrefRangeEnd = 1149298, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr GetMethodID(string clazz, string methodName, string signature)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(clazz);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(methodName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(signature);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndroidReflection.NativeMethodInfoPtr_GetMethodID_Private_Static_IntPtr_String_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00004DE8 File Offset: 0x00002FE8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1149310, RefRangeEnd = 1149311, XrefRangeStart = 1149298, XrefRangeEnd = 1149310, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr GetConstructorMember(IntPtr jclass, string signature)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref jclass;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(signature);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndroidReflection.NativeMethodInfoPtr_GetConstructorMember_Public_Static_IntPtr_IntPtr_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000086 RID: 134 RVA: 0x00004E54 File Offset: 0x00003054
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1149326, RefRangeEnd = 1149327, XrefRangeStart = 1149311, XrefRangeEnd = 1149326, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr GetMethodMember(IntPtr jclass, string methodName, string signature, bool isStatic)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref jclass;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(methodName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(signature);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isStatic;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndroidReflection.NativeMethodInfoPtr_GetMethodMember_Public_Static_IntPtr_IntPtr_String_String_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000087 RID: 135 RVA: 0x00004EEC File Offset: 0x000030EC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1149342, RefRangeEnd = 1149343, XrefRangeStart = 1149327, XrefRangeEnd = 1149342, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr GetFieldMember(IntPtr jclass, string fieldName, string signature, bool isStatic)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref jclass;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(fieldName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(signature);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isStatic;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndroidReflection.NativeMethodInfoPtr_GetFieldMember_Public_Static_IntPtr_IntPtr_String_String_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000088 RID: 136 RVA: 0x00004F84 File Offset: 0x00003184
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1149343, XrefRangeEnd = 1149348, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr GetFieldClass(IntPtr field)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref field;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndroidReflection.NativeMethodInfoPtr_GetFieldClass_Public_Static_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000089 RID: 137 RVA: 0x00004FD8 File Offset: 0x000031D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1149348, XrefRangeEnd = 1149358, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetFieldSignature(IntPtr field)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref field;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndroidReflection.NativeMethodInfoPtr_GetFieldSignature_Public_Static_String_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600008A RID: 138 RVA: 0x00005028 File Offset: 0x00003228
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1149358, XrefRangeEnd = 1149367, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr NewProxyInstance(IntPtr player, IntPtr delegateHandle, IntPtr interfaze)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref player;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref delegateHandle;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref interfaze;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndroidReflection.NativeMethodInfoPtr_NewProxyInstance_Public_Static_IntPtr_IntPtr_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600008B RID: 139 RVA: 0x000050A4 File Offset: 0x000032A4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1149378, RefRangeEnd = 1149380, XrefRangeStart = 1149367, XrefRangeEnd = 1149378, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetNativeExceptionOnProxy(IntPtr proxy, Exception e, bool methodNotFound)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref proxy;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(e);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref methodNotFound;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndroidReflection.NativeMethodInfoPtr_SetNativeExceptionOnProxy_Public_Static_Void_IntPtr_Exception_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00005114 File Offset: 0x00003314
		// Note: this type is marked as 'beforefieldinit'.
		static AndroidReflection()
		{
			Il2CppClassPointerStore<AndroidReflection>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.AndroidJNIModule.dll", "UnityEngine", "AndroidReflection");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AndroidReflection>.NativeClassPtr);
			AndroidReflection.NativeFieldInfoPtr_s_ReflectionHelperClass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AndroidReflection>.NativeClassPtr, "s_ReflectionHelperClass");
			AndroidReflection.NativeFieldInfoPtr_s_ReflectionHelperGetConstructorID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AndroidReflection>.NativeClassPtr, "s_ReflectionHelperGetConstructorID");
			AndroidReflection.NativeFieldInfoPtr_s_ReflectionHelperGetMethodID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AndroidReflection>.NativeClassPtr, "s_ReflectionHelperGetMethodID");
			AndroidReflection.NativeFieldInfoPtr_s_ReflectionHelperGetFieldID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AndroidReflection>.NativeClassPtr, "s_ReflectionHelperGetFieldID");
			AndroidReflection.NativeFieldInfoPtr_s_ReflectionHelperGetFieldSignature = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AndroidReflection>.NativeClassPtr, "s_ReflectionHelperGetFieldSignature");
			AndroidReflection.NativeFieldInfoPtr_s_ReflectionHelperNewProxyInstance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AndroidReflection>.NativeClassPtr, "s_ReflectionHelperNewProxyInstance");
			AndroidReflection.NativeFieldInfoPtr_s_ReflectionHelperSetNativeExceptionOnProxy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AndroidReflection>.NativeClassPtr, "s_ReflectionHelperSetNativeExceptionOnProxy");
			AndroidReflection.NativeFieldInfoPtr_s_FieldGetDeclaringClass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AndroidReflection>.NativeClassPtr, "s_FieldGetDeclaringClass");
			AndroidReflection.NativeMethodInfoPtr_IsPrimitive_Public_Static_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndroidReflection>.NativeClassPtr, 100663362);
			AndroidReflection.NativeMethodInfoPtr_IsAssignableFrom_Public_Static_Boolean_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndroidReflection>.NativeClassPtr, 100663363);
			AndroidReflection.NativeMethodInfoPtr_GetStaticMethodID_Private_Static_IntPtr_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndroidReflection>.NativeClassPtr, 100663364);
			AndroidReflection.NativeMethodInfoPtr_GetMethodID_Private_Static_IntPtr_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndroidReflection>.NativeClassPtr, 100663365);
			AndroidReflection.NativeMethodInfoPtr_GetConstructorMember_Public_Static_IntPtr_IntPtr_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndroidReflection>.NativeClassPtr, 100663366);
			AndroidReflection.NativeMethodInfoPtr_GetMethodMember_Public_Static_IntPtr_IntPtr_String_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndroidReflection>.NativeClassPtr, 100663367);
			AndroidReflection.NativeMethodInfoPtr_GetFieldMember_Public_Static_IntPtr_IntPtr_String_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndroidReflection>.NativeClassPtr, 100663368);
			AndroidReflection.NativeMethodInfoPtr_GetFieldClass_Public_Static_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndroidReflection>.NativeClassPtr, 100663369);
			AndroidReflection.NativeMethodInfoPtr_GetFieldSignature_Public_Static_String_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndroidReflection>.NativeClassPtr, 100663370);
			AndroidReflection.NativeMethodInfoPtr_NewProxyInstance_Public_Static_IntPtr_IntPtr_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndroidReflection>.NativeClassPtr, 100663371);
			AndroidReflection.NativeMethodInfoPtr_SetNativeExceptionOnProxy_Public_Static_Void_IntPtr_Exception_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndroidReflection>.NativeClassPtr, 100663372);
		}

		// Token: 0x0600008D RID: 141 RVA: 0x0000249C File Offset: 0x0000069C
		public AndroidReflection(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600008E RID: 142 RVA: 0x000052C0 File Offset: 0x000034C0
		// (set) Token: 0x0600008F RID: 143 RVA: 0x000052EB File Offset: 0x000034EB
		public unsafe static GlobalJavaObjectRef s_ReflectionHelperClass
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AndroidReflection.NativeFieldInfoPtr_s_ReflectionHelperClass, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GlobalJavaObjectRef>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AndroidReflection.NativeFieldInfoPtr_s_ReflectionHelperClass, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000090 RID: 144 RVA: 0x00005300 File Offset: 0x00003500
		// (set) Token: 0x06000091 RID: 145 RVA: 0x0000531E File Offset: 0x0000351E
		public unsafe static IntPtr s_ReflectionHelperGetConstructorID
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AndroidReflection.NativeFieldInfoPtr_s_ReflectionHelperGetConstructorID, (void*)(&intPtr));
				return intPtr;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AndroidReflection.NativeFieldInfoPtr_s_ReflectionHelperGetConstructorID, (void*)(&value));
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000092 RID: 146 RVA: 0x00005330 File Offset: 0x00003530
		// (set) Token: 0x06000093 RID: 147 RVA: 0x0000534E File Offset: 0x0000354E
		public unsafe static IntPtr s_ReflectionHelperGetMethodID
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AndroidReflection.NativeFieldInfoPtr_s_ReflectionHelperGetMethodID, (void*)(&intPtr));
				return intPtr;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AndroidReflection.NativeFieldInfoPtr_s_ReflectionHelperGetMethodID, (void*)(&value));
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000094 RID: 148 RVA: 0x00005360 File Offset: 0x00003560
		// (set) Token: 0x06000095 RID: 149 RVA: 0x0000537E File Offset: 0x0000357E
		public unsafe static IntPtr s_ReflectionHelperGetFieldID
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AndroidReflection.NativeFieldInfoPtr_s_ReflectionHelperGetFieldID, (void*)(&intPtr));
				return intPtr;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AndroidReflection.NativeFieldInfoPtr_s_ReflectionHelperGetFieldID, (void*)(&value));
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000096 RID: 150 RVA: 0x00005390 File Offset: 0x00003590
		// (set) Token: 0x06000097 RID: 151 RVA: 0x000053AE File Offset: 0x000035AE
		public unsafe static IntPtr s_ReflectionHelperGetFieldSignature
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AndroidReflection.NativeFieldInfoPtr_s_ReflectionHelperGetFieldSignature, (void*)(&intPtr));
				return intPtr;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AndroidReflection.NativeFieldInfoPtr_s_ReflectionHelperGetFieldSignature, (void*)(&value));
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000098 RID: 152 RVA: 0x000053C0 File Offset: 0x000035C0
		// (set) Token: 0x06000099 RID: 153 RVA: 0x000053DE File Offset: 0x000035DE
		public unsafe static IntPtr s_ReflectionHelperNewProxyInstance
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AndroidReflection.NativeFieldInfoPtr_s_ReflectionHelperNewProxyInstance, (void*)(&intPtr));
				return intPtr;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AndroidReflection.NativeFieldInfoPtr_s_ReflectionHelperNewProxyInstance, (void*)(&value));
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600009A RID: 154 RVA: 0x000053F0 File Offset: 0x000035F0
		// (set) Token: 0x0600009B RID: 155 RVA: 0x0000540E File Offset: 0x0000360E
		public unsafe static IntPtr s_ReflectionHelperSetNativeExceptionOnProxy
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AndroidReflection.NativeFieldInfoPtr_s_ReflectionHelperSetNativeExceptionOnProxy, (void*)(&intPtr));
				return intPtr;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AndroidReflection.NativeFieldInfoPtr_s_ReflectionHelperSetNativeExceptionOnProxy, (void*)(&value));
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600009C RID: 156 RVA: 0x00005420 File Offset: 0x00003620
		// (set) Token: 0x0600009D RID: 157 RVA: 0x0000543E File Offset: 0x0000363E
		public unsafe static IntPtr s_FieldGetDeclaringClass
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AndroidReflection.NativeFieldInfoPtr_s_FieldGetDeclaringClass, (void*)(&intPtr));
				return intPtr;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AndroidReflection.NativeFieldInfoPtr_s_FieldGetDeclaringClass, (void*)(&value));
			}
		}

		// Token: 0x0400005A RID: 90
		private static readonly IntPtr NativeFieldInfoPtr_s_ReflectionHelperClass;

		// Token: 0x0400005B RID: 91
		private static readonly IntPtr NativeFieldInfoPtr_s_ReflectionHelperGetConstructorID;

		// Token: 0x0400005C RID: 92
		private static readonly IntPtr NativeFieldInfoPtr_s_ReflectionHelperGetMethodID;

		// Token: 0x0400005D RID: 93
		private static readonly IntPtr NativeFieldInfoPtr_s_ReflectionHelperGetFieldID;

		// Token: 0x0400005E RID: 94
		private static readonly IntPtr NativeFieldInfoPtr_s_ReflectionHelperGetFieldSignature;

		// Token: 0x0400005F RID: 95
		private static readonly IntPtr NativeFieldInfoPtr_s_ReflectionHelperNewProxyInstance;

		// Token: 0x04000060 RID: 96
		private static readonly IntPtr NativeFieldInfoPtr_s_ReflectionHelperSetNativeExceptionOnProxy;

		// Token: 0x04000061 RID: 97
		private static readonly IntPtr NativeFieldInfoPtr_s_FieldGetDeclaringClass;

		// Token: 0x04000062 RID: 98
		private static readonly IntPtr NativeMethodInfoPtr_IsPrimitive_Public_Static_Boolean_Type_0;

		// Token: 0x04000063 RID: 99
		private static readonly IntPtr NativeMethodInfoPtr_IsAssignableFrom_Public_Static_Boolean_Type_Type_0;

		// Token: 0x04000064 RID: 100
		private static readonly IntPtr NativeMethodInfoPtr_GetStaticMethodID_Private_Static_IntPtr_String_String_String_0;

		// Token: 0x04000065 RID: 101
		private static readonly IntPtr NativeMethodInfoPtr_GetMethodID_Private_Static_IntPtr_String_String_String_0;

		// Token: 0x04000066 RID: 102
		private static readonly IntPtr NativeMethodInfoPtr_GetConstructorMember_Public_Static_IntPtr_IntPtr_String_0;

		// Token: 0x04000067 RID: 103
		private static readonly IntPtr NativeMethodInfoPtr_GetMethodMember_Public_Static_IntPtr_IntPtr_String_String_Boolean_0;

		// Token: 0x04000068 RID: 104
		private static readonly IntPtr NativeMethodInfoPtr_GetFieldMember_Public_Static_IntPtr_IntPtr_String_String_Boolean_0;

		// Token: 0x04000069 RID: 105
		private static readonly IntPtr NativeMethodInfoPtr_GetFieldClass_Public_Static_IntPtr_IntPtr_0;

		// Token: 0x0400006A RID: 106
		private static readonly IntPtr NativeMethodInfoPtr_GetFieldSignature_Public_Static_String_IntPtr_0;

		// Token: 0x0400006B RID: 107
		private static readonly IntPtr NativeMethodInfoPtr_NewProxyInstance_Public_Static_IntPtr_IntPtr_IntPtr_IntPtr_0;

		// Token: 0x0400006C RID: 108
		private static readonly IntPtr NativeMethodInfoPtr_SetNativeExceptionOnProxy_Public_Static_Void_IntPtr_Exception_Boolean_0;
	}
}
