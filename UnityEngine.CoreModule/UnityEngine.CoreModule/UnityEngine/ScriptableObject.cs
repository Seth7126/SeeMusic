using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Reflection;

namespace UnityEngine
{
	// Token: 0x02000598 RID: 1432
	public class ScriptableObject : Object
	{
		// Token: 0x06001DAE RID: 7598 RVA: 0x0005F518 File Offset: 0x0005D718
		[CallerCount(57)]
		[CachedScanResults(RefRangeStart = 809903, RefRangeEnd = 809960, XrefRangeStart = 809897, XrefRangeEnd = 809903, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ScriptableObject()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ScriptableObject>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableObject.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001DAF RID: 7599 RVA: 0x0005F564 File Offset: 0x0005D764
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 809962, RefRangeEnd = 809969, XrefRangeStart = 809960, XrefRangeEnd = 809962, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ScriptableObject CreateInstance(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableObject.NativeMethodInfoPtr_CreateInstance_Public_Static_ScriptableObject_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ScriptableObject>(intPtr3) : null;
			}
		}

		// Token: 0x06001DB0 RID: 7600 RVA: 0x0005F5C4 File Offset: 0x0005D7C4
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 809975, RefRangeEnd = 809983, XrefRangeStart = 809969, XrefRangeEnd = 809975, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T CreateInstance<T>() where T : ScriptableObject
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableObject.MethodInfoStoreGeneric_CreateInstance_Public_Static_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x06001DB1 RID: 7601 RVA: 0x0005F604 File Offset: 0x0005D804
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 809983, XrefRangeEnd = 809985, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CreateScriptableObject(ScriptableObject self)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(self);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableObject.NativeMethodInfoPtr_CreateScriptableObject_Private_Static_Void_ScriptableObject_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001DB2 RID: 7602 RVA: 0x0005F650 File Offset: 0x0005D850
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 809985, XrefRangeEnd = 809987, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ScriptableObject CreateScriptableObjectInstanceFromType(Type type, bool applyDefaultsAndReset)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref applyDefaultsAndReset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableObject.NativeMethodInfoPtr_CreateScriptableObjectInstanceFromType_Internal_Static_ScriptableObject_Type_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ScriptableObject>(intPtr3) : null;
		}

		// Token: 0x06001DB3 RID: 7603 RVA: 0x0005F6C4 File Offset: 0x0005D8C4
		// Note: this type is marked as 'beforefieldinit'.
		static ScriptableObject()
		{
			Il2CppClassPointerStore<ScriptableObject>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "ScriptableObject");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScriptableObject>.NativeClassPtr);
			ScriptableObject.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableObject>.NativeClassPtr, 100665475);
			ScriptableObject.NativeMethodInfoPtr_CreateInstance_Public_Static_ScriptableObject_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableObject>.NativeClassPtr, 100665476);
			ScriptableObject.NativeMethodInfoPtr_CreateInstance_Public_Static_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableObject>.NativeClassPtr, 100665477);
			ScriptableObject.NativeMethodInfoPtr_CreateScriptableObject_Private_Static_Void_ScriptableObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableObject>.NativeClassPtr, 100665478);
			ScriptableObject.NativeMethodInfoPtr_CreateScriptableObjectInstanceFromType_Internal_Static_ScriptableObject_Type_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableObject>.NativeClassPtr, 100665479);
			ScriptableObject.SetDirtyDelegateField = IL2CPP.ResolveICall<ScriptableObject.SetDirtyDelegate>("UnityEngine.ScriptableObject::SetDirty");
			ScriptableObject.CreateScriptableObjectInstanceFromNameDelegateField = IL2CPP.ResolveICall<ScriptableObject.CreateScriptableObjectInstanceFromNameDelegate>("UnityEngine.ScriptableObject::CreateScriptableObjectInstanceFromName");
			ScriptableObject.ResetAndApplyDefaultInstancesDelegateField = IL2CPP.ResolveICall<ScriptableObject.ResetAndApplyDefaultInstancesDelegate>("UnityEngine.ScriptableObject::ResetAndApplyDefaultInstances");
		}

		// Token: 0x06001DB4 RID: 7604 RVA: 0x0001B9E9 File Offset: 0x00019BE9
		public ScriptableObject(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06001DB5 RID: 7605 RVA: 0x0005F785 File Offset: 0x0005D985
		public void SetDirty()
		{
			ScriptableObject.SetDirtyDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x06001DB6 RID: 7606 RVA: 0x0005F798 File Offset: 0x0005D998
		public static ScriptableObject CreateInstance(string className)
		{
			return ScriptableObject.CreateScriptableObjectInstanceFromName(className);
		}

		// Token: 0x06001DB7 RID: 7607 RVA: 0x0000386C File Offset: 0x00001A6C
		public static ScriptableObject CreateInstance(Type type, Action<ScriptableObject> initialize)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06001DB8 RID: 7608 RVA: 0x0005F7B0 File Offset: 0x0005D9B0
		public static ScriptableObject CreateScriptableObjectInstanceFromName(string className)
		{
			IntPtr intPtr = ScriptableObject.CreateScriptableObjectInstanceFromNameDelegateField(IL2CPP.ManagedStringToIl2Cpp(className));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptableObject>(intPtr2) : null;
		}

		// Token: 0x06001DB9 RID: 7609 RVA: 0x0005F7E8 File Offset: 0x0005D9E8
		public static void ResetAndApplyDefaultInstances(Object obj)
		{
			ScriptableObject.ResetAndApplyDefaultInstancesDelegateField(IL2CPP.Il2CppObjectBaseToPtr(obj));
		}

		// Token: 0x0400129F RID: 4767
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040012A0 RID: 4768
		private static readonly IntPtr NativeMethodInfoPtr_CreateInstance_Public_Static_ScriptableObject_Type_0;

		// Token: 0x040012A1 RID: 4769
		private static readonly IntPtr NativeMethodInfoPtr_CreateInstance_Public_Static_T_0;

		// Token: 0x040012A2 RID: 4770
		private static readonly IntPtr NativeMethodInfoPtr_CreateScriptableObject_Private_Static_Void_ScriptableObject_0;

		// Token: 0x040012A3 RID: 4771
		private static readonly IntPtr NativeMethodInfoPtr_CreateScriptableObjectInstanceFromType_Internal_Static_ScriptableObject_Type_Boolean_0;

		// Token: 0x040012A4 RID: 4772
		private static readonly ScriptableObject.SetDirtyDelegate SetDirtyDelegateField;

		// Token: 0x040012A5 RID: 4773
		private static readonly ScriptableObject.CreateScriptableObjectInstanceFromNameDelegate CreateScriptableObjectInstanceFromNameDelegateField;

		// Token: 0x040012A6 RID: 4774
		private static readonly ScriptableObject.ResetAndApplyDefaultInstancesDelegate ResetAndApplyDefaultInstancesDelegateField;

		// Token: 0x02000599 RID: 1433
		private sealed class MethodInfoStoreGeneric_CreateInstance_Public_Static_T_0<T>
		{
			// Token: 0x040012A7 RID: 4775
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ScriptableObject.NativeMethodInfoPtr_CreateInstance_Public_Static_T_0, Il2CppClassPointerStore<ScriptableObject>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200059A RID: 1434
		// (Invoke) Token: 0x06001DBC RID: 7612
		private delegate void SetDirtyDelegate(IntPtr @this);

		// Token: 0x0200059B RID: 1435
		// (Invoke) Token: 0x06001DBE RID: 7614
		private delegate IntPtr CreateScriptableObjectInstanceFromNameDelegate(IntPtr className);

		// Token: 0x0200059C RID: 1436
		// (Invoke) Token: 0x06001DC0 RID: 7616
		private delegate void ResetAndApplyDefaultInstancesDelegate(IntPtr obj);
	}
}
