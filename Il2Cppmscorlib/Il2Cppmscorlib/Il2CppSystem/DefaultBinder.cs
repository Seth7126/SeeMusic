using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Globalization;
using Il2CppSystem.Reflection;

namespace Il2CppSystem
{
	// Token: 0x020001D6 RID: 470
	[Serializable]
	public class DefaultBinder : Binder
	{
		// Token: 0x06001658 RID: 5720 RVA: 0x000895C4 File Offset: 0x000877C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1275990, XrefRangeEnd = 1276147, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override MethodBase BindToMethod(BindingFlags bindingAttr, Il2CppReferenceArray<MethodBase> match, ref Il2CppReferenceArray<Object> args, Il2CppReferenceArray<ParameterModifier> modifiers, CultureInfo cultureInfo, Il2CppStringArray names, out Object state)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref bindingAttr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(match);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(args);
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(modifiers);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cultureInfo);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(names);
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DefaultBinder.NativeMethodInfoPtr_BindToMethod_Public_Virtual_MethodBase_BindingFlags_Il2CppReferenceArray_1_MethodBase_byref_Il2CppReferenceArray_1_Object_Il2CppReferenceArray_1_ParameterModifier_CultureInfo_Il2CppStringArray_byref_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			args = ((intPtr5 == 0) ? null : new Il2CppReferenceArray(intPtr5));
			IntPtr intPtr6 = intPtr2;
			state = ((intPtr6 == 0) ? null : new Object(intPtr6));
			IntPtr intPtr7 = intPtr3;
			return (intPtr7 != 0) ? Il2CppObjectPool.Get<MethodBase>(intPtr7) : null;
		}

		// Token: 0x06001659 RID: 5721 RVA: 0x00089700 File Offset: 0x00087900
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1276147, XrefRangeEnd = 1276186, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override FieldInfo BindToField(BindingFlags bindingAttr, Il2CppReferenceArray<FieldInfo> match, Object value, CultureInfo cultureInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref bindingAttr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(match);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cultureInfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DefaultBinder.NativeMethodInfoPtr_BindToField_Public_Virtual_FieldInfo_BindingFlags_Il2CppReferenceArray_1_FieldInfo_Object_CultureInfo_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<FieldInfo>(intPtr3) : null;
		}

		// Token: 0x0600165A RID: 5722 RVA: 0x000897BC File Offset: 0x000879BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1276186, XrefRangeEnd = 1276290, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override PropertyInfo SelectProperty(BindingFlags bindingAttr, Il2CppReferenceArray<PropertyInfo> match, Type returnType, Il2CppReferenceArray<Type> indexes, Il2CppReferenceArray<ParameterModifier> modifiers)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref bindingAttr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(match);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(returnType);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(indexes);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(modifiers);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DefaultBinder.NativeMethodInfoPtr_SelectProperty_Public_Virtual_PropertyInfo_BindingFlags_Il2CppReferenceArray_1_PropertyInfo_Type_Il2CppReferenceArray_1_Type_Il2CppReferenceArray_1_ParameterModifier_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PropertyInfo>(intPtr3) : null;
		}

		// Token: 0x0600165B RID: 5723 RVA: 0x00089890 File Offset: 0x00087A90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1276290, XrefRangeEnd = 1276298, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Object ChangeType(Object value, Type type, CultureInfo cultureInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cultureInfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DefaultBinder.NativeMethodInfoPtr_ChangeType_Public_Virtual_Object_Object_Type_CultureInfo_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x0600165C RID: 5724 RVA: 0x00089938 File Offset: 0x00087B38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1276298, XrefRangeEnd = 1276309, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void ReorderArgumentArray(ref Il2CppReferenceArray<Object> args, Object state)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(args);
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DefaultBinder.NativeMethodInfoPtr_ReorderArgumentArray_Public_Virtual_Void_byref_Il2CppReferenceArray_1_Object_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			args = ((intPtr4 == 0) ? null : new Il2CppReferenceArray(intPtr4));
		}

		// Token: 0x0600165D RID: 5725 RVA: 0x000899D4 File Offset: 0x00087BD4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1276320, RefRangeEnd = 1276321, XrefRangeStart = 1276309, XrefRangeEnd = 1276320, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MethodBase ExactBinding(Il2CppReferenceArray<MethodBase> match, Il2CppReferenceArray<Type> types, Il2CppReferenceArray<ParameterModifier> modifiers)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(match);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(types);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(modifiers);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultBinder.NativeMethodInfoPtr_ExactBinding_Public_Static_MethodBase_Il2CppReferenceArray_1_MethodBase_Il2CppReferenceArray_1_Type_Il2CppReferenceArray_1_ParameterModifier_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodBase>(intPtr3) : null;
		}

		// Token: 0x0600165E RID: 5726 RVA: 0x00089A64 File Offset: 0x00087C64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1276321, XrefRangeEnd = 1276336, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PropertyInfo ExactPropertyBinding(Il2CppReferenceArray<PropertyInfo> match, Type returnType, Il2CppReferenceArray<Type> types, Il2CppReferenceArray<ParameterModifier> modifiers)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(match);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(returnType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(types);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(modifiers);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultBinder.NativeMethodInfoPtr_ExactPropertyBinding_Public_Static_PropertyInfo_Il2CppReferenceArray_1_PropertyInfo_Type_Il2CppReferenceArray_1_Type_Il2CppReferenceArray_1_ParameterModifier_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PropertyInfo>(intPtr3) : null;
		}

		// Token: 0x0600165F RID: 5727 RVA: 0x00089B0C File Offset: 0x00087D0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1276336, XrefRangeEnd = 1276369, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int FindMostSpecific(Il2CppReferenceArray<ParameterInfo> p1, Il2CppStructArray<int> paramOrder1, Type paramArrayType1, Il2CppReferenceArray<ParameterInfo> p2, Il2CppStructArray<int> paramOrder2, Type paramArrayType2, Il2CppReferenceArray<Type> types, Il2CppReferenceArray<Object> args)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(p1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(paramOrder1);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(paramArrayType1);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(p2);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(paramOrder2);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(paramArrayType2);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(types);
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultBinder.NativeMethodInfoPtr_FindMostSpecific_Private_Static_Int32_Il2CppReferenceArray_1_ParameterInfo_Il2CppStructArray_1_Int32_Type_Il2CppReferenceArray_1_ParameterInfo_Il2CppStructArray_1_Int32_Type_Il2CppReferenceArray_1_Type_Il2CppReferenceArray_1_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001660 RID: 5728 RVA: 0x00089C0C File Offset: 0x00087E0C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1276405, RefRangeEnd = 1276409, XrefRangeStart = 1276369, XrefRangeEnd = 1276405, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int FindMostSpecificType(Type c1, Type c2, Type t)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(c1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(c2);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(t);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultBinder.NativeMethodInfoPtr_FindMostSpecificType_Private_Static_Int32_Type_Type_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001661 RID: 5729 RVA: 0x00089C94 File Offset: 0x00087E94
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1276445, RefRangeEnd = 1276447, XrefRangeStart = 1276409, XrefRangeEnd = 1276445, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int FindMostSpecificMethod(MethodBase m1, Il2CppStructArray<int> paramOrder1, Type paramArrayType1, MethodBase m2, Il2CppStructArray<int> paramOrder2, Type paramArrayType2, Il2CppReferenceArray<Type> types, Il2CppReferenceArray<Object> args)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(m1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(paramOrder1);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(paramArrayType1);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(m2);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(paramOrder2);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(paramArrayType2);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(types);
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultBinder.NativeMethodInfoPtr_FindMostSpecificMethod_Private_Static_Int32_MethodBase_Il2CppStructArray_1_Int32_Type_MethodBase_Il2CppStructArray_1_Int32_Type_Il2CppReferenceArray_1_Type_Il2CppReferenceArray_1_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001662 RID: 5730 RVA: 0x00089D94 File Offset: 0x00087F94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1276447, XrefRangeEnd = 1276453, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int FindMostSpecificField(FieldInfo cur1, FieldInfo cur2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cur1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cur2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultBinder.NativeMethodInfoPtr_FindMostSpecificField_Private_Static_Int32_FieldInfo_FieldInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001663 RID: 5731 RVA: 0x00089E04 File Offset: 0x00088004
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1276459, RefRangeEnd = 1276460, XrefRangeStart = 1276453, XrefRangeEnd = 1276459, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int FindMostSpecificProperty(PropertyInfo cur1, PropertyInfo cur2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cur1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cur2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultBinder.NativeMethodInfoPtr_FindMostSpecificProperty_Private_Static_Int32_PropertyInfo_PropertyInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001664 RID: 5732 RVA: 0x00089E74 File Offset: 0x00088074
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1276460, XrefRangeEnd = 1276464, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CompareMethodSigAndName(MethodBase m1, MethodBase m2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(m1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(m2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultBinder.NativeMethodInfoPtr_CompareMethodSigAndName_Internal_Static_Boolean_MethodBase_MethodBase_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001665 RID: 5733 RVA: 0x00089EE4 File Offset: 0x000880E4
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1276468, RefRangeEnd = 1276473, XrefRangeStart = 1276464, XrefRangeEnd = 1276468, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetHierarchyDepth(Type t)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultBinder.NativeMethodInfoPtr_GetHierarchyDepth_Internal_Static_Int32_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001666 RID: 5734 RVA: 0x00089F3C File Offset: 0x0008813C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1276477, RefRangeEnd = 1276478, XrefRangeStart = 1276473, XrefRangeEnd = 1276477, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MethodBase FindMostDerivedNewSlotMeth(Il2CppReferenceArray<MethodBase> match, int cMatches)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(match);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cMatches;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultBinder.NativeMethodInfoPtr_FindMostDerivedNewSlotMeth_Internal_Static_MethodBase_Il2CppReferenceArray_1_MethodBase_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodBase>(intPtr3) : null;
		}

		// Token: 0x06001667 RID: 5735 RVA: 0x00089FB0 File Offset: 0x000881B0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1276487, RefRangeEnd = 1276489, XrefRangeStart = 1276478, XrefRangeEnd = 1276487, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ReorderParams(Il2CppStructArray<int> paramOrder, Il2CppReferenceArray<Object> vars)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(paramOrder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(vars);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultBinder.NativeMethodInfoPtr_ReorderParams_Private_Static_Void_Il2CppStructArray_1_Int32_Il2CppReferenceArray_1_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001668 RID: 5736 RVA: 0x0008A014 File Offset: 0x00088214
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1276496, RefRangeEnd = 1276497, XrefRangeStart = 1276489, XrefRangeEnd = 1276496, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CreateParamOrder(Il2CppStructArray<int> paramOrder, Il2CppReferenceArray<ParameterInfo> pars, Il2CppStringArray names)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(paramOrder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pars);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(names);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultBinder.NativeMethodInfoPtr_CreateParamOrder_Private_Static_Boolean_Il2CppStructArray_1_Int32_Il2CppReferenceArray_1_ParameterInfo_Il2CppStringArray_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001669 RID: 5737 RVA: 0x0008A09C File Offset: 0x0008829C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1276507, RefRangeEnd = 1276513, XrefRangeStart = 1276497, XrefRangeEnd = 1276507, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CanConvertPrimitive(RuntimeType source, RuntimeType target)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(target);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultBinder.NativeMethodInfoPtr_CanConvertPrimitive_Private_Static_Boolean_RuntimeType_RuntimeType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600166A RID: 5738 RVA: 0x0008A10C File Offset: 0x0008830C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1276525, RefRangeEnd = 1276528, XrefRangeStart = 1276513, XrefRangeEnd = 1276525, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CanConvertPrimitiveObjectToType(Object source, RuntimeType type)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultBinder.NativeMethodInfoPtr_CanConvertPrimitiveObjectToType_Private_Static_Boolean_Object_RuntimeType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600166B RID: 5739 RVA: 0x0008A17C File Offset: 0x0008837C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1276528, XrefRangeEnd = 1276532, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CompareMethodSig(MethodBase m1, MethodBase m2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(m1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(m2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultBinder.NativeMethodInfoPtr_CompareMethodSig_Internal_Static_Boolean_MethodBase_MethodBase_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600166C RID: 5740 RVA: 0x0008A1EC File Offset: 0x000883EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1276532, XrefRangeEnd = 1276580, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override MethodBase SelectMethod(BindingFlags bindingAttr, Il2CppReferenceArray<MethodBase> match, Il2CppReferenceArray<Type> types, Il2CppReferenceArray<ParameterModifier> modifiers)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref bindingAttr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(match);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(types);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(modifiers);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultBinder.NativeMethodInfoPtr_SelectMethod_Public_Virtual_Final_MethodBase_BindingFlags_Il2CppReferenceArray_1_MethodBase_Il2CppReferenceArray_1_Type_Il2CppReferenceArray_1_ParameterModifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodBase>(intPtr3) : null;
		}

		// Token: 0x0600166D RID: 5741 RVA: 0x0008A29C File Offset: 0x0008849C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1276592, RefRangeEnd = 1276593, XrefRangeStart = 1276580, XrefRangeEnd = 1276592, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CanChangePrimitive(Type source, Type target)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(target);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultBinder.NativeMethodInfoPtr_CanChangePrimitive_Private_Static_Boolean_Type_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600166E RID: 5742 RVA: 0x0008A30C File Offset: 0x0008850C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1276593, XrefRangeEnd = 1276602, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CanPrimitiveWiden(Type source, Type target)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(target);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultBinder.NativeMethodInfoPtr_CanPrimitiveWiden_Private_Static_Boolean_Type_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600166F RID: 5743 RVA: 0x0008A37C File Offset: 0x0008857C
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DefaultBinder()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DefaultBinder>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultBinder.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001670 RID: 5744 RVA: 0x0008A3C8 File Offset: 0x000885C8
		// Note: this type is marked as 'beforefieldinit'.
		static DefaultBinder()
		{
			Il2CppClassPointerStore<DefaultBinder>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "DefaultBinder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DefaultBinder>.NativeClassPtr);
			DefaultBinder.NativeFieldInfoPtr__primitiveConversions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultBinder>.NativeClassPtr, "_primitiveConversions");
			DefaultBinder.NativeMethodInfoPtr_BindToMethod_Public_Virtual_MethodBase_BindingFlags_Il2CppReferenceArray_1_MethodBase_byref_Il2CppReferenceArray_1_Object_Il2CppReferenceArray_1_ParameterModifier_CultureInfo_Il2CppStringArray_byref_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultBinder>.NativeClassPtr, 100666829);
			DefaultBinder.NativeMethodInfoPtr_BindToField_Public_Virtual_FieldInfo_BindingFlags_Il2CppReferenceArray_1_FieldInfo_Object_CultureInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultBinder>.NativeClassPtr, 100666830);
			DefaultBinder.NativeMethodInfoPtr_SelectProperty_Public_Virtual_PropertyInfo_BindingFlags_Il2CppReferenceArray_1_PropertyInfo_Type_Il2CppReferenceArray_1_Type_Il2CppReferenceArray_1_ParameterModifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultBinder>.NativeClassPtr, 100666831);
			DefaultBinder.NativeMethodInfoPtr_ChangeType_Public_Virtual_Object_Object_Type_CultureInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultBinder>.NativeClassPtr, 100666832);
			DefaultBinder.NativeMethodInfoPtr_ReorderArgumentArray_Public_Virtual_Void_byref_Il2CppReferenceArray_1_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultBinder>.NativeClassPtr, 100666833);
			DefaultBinder.NativeMethodInfoPtr_ExactBinding_Public_Static_MethodBase_Il2CppReferenceArray_1_MethodBase_Il2CppReferenceArray_1_Type_Il2CppReferenceArray_1_ParameterModifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultBinder>.NativeClassPtr, 100666834);
			DefaultBinder.NativeMethodInfoPtr_ExactPropertyBinding_Public_Static_PropertyInfo_Il2CppReferenceArray_1_PropertyInfo_Type_Il2CppReferenceArray_1_Type_Il2CppReferenceArray_1_ParameterModifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultBinder>.NativeClassPtr, 100666835);
			DefaultBinder.NativeMethodInfoPtr_FindMostSpecific_Private_Static_Int32_Il2CppReferenceArray_1_ParameterInfo_Il2CppStructArray_1_Int32_Type_Il2CppReferenceArray_1_ParameterInfo_Il2CppStructArray_1_Int32_Type_Il2CppReferenceArray_1_Type_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultBinder>.NativeClassPtr, 100666836);
			DefaultBinder.NativeMethodInfoPtr_FindMostSpecificType_Private_Static_Int32_Type_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultBinder>.NativeClassPtr, 100666837);
			DefaultBinder.NativeMethodInfoPtr_FindMostSpecificMethod_Private_Static_Int32_MethodBase_Il2CppStructArray_1_Int32_Type_MethodBase_Il2CppStructArray_1_Int32_Type_Il2CppReferenceArray_1_Type_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultBinder>.NativeClassPtr, 100666838);
			DefaultBinder.NativeMethodInfoPtr_FindMostSpecificField_Private_Static_Int32_FieldInfo_FieldInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultBinder>.NativeClassPtr, 100666839);
			DefaultBinder.NativeMethodInfoPtr_FindMostSpecificProperty_Private_Static_Int32_PropertyInfo_PropertyInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultBinder>.NativeClassPtr, 100666840);
			DefaultBinder.NativeMethodInfoPtr_CompareMethodSigAndName_Internal_Static_Boolean_MethodBase_MethodBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultBinder>.NativeClassPtr, 100666841);
			DefaultBinder.NativeMethodInfoPtr_GetHierarchyDepth_Internal_Static_Int32_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultBinder>.NativeClassPtr, 100666842);
			DefaultBinder.NativeMethodInfoPtr_FindMostDerivedNewSlotMeth_Internal_Static_MethodBase_Il2CppReferenceArray_1_MethodBase_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultBinder>.NativeClassPtr, 100666843);
			DefaultBinder.NativeMethodInfoPtr_ReorderParams_Private_Static_Void_Il2CppStructArray_1_Int32_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultBinder>.NativeClassPtr, 100666844);
			DefaultBinder.NativeMethodInfoPtr_CreateParamOrder_Private_Static_Boolean_Il2CppStructArray_1_Int32_Il2CppReferenceArray_1_ParameterInfo_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultBinder>.NativeClassPtr, 100666845);
			DefaultBinder.NativeMethodInfoPtr_CanConvertPrimitive_Private_Static_Boolean_RuntimeType_RuntimeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultBinder>.NativeClassPtr, 100666846);
			DefaultBinder.NativeMethodInfoPtr_CanConvertPrimitiveObjectToType_Private_Static_Boolean_Object_RuntimeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultBinder>.NativeClassPtr, 100666847);
			DefaultBinder.NativeMethodInfoPtr_CompareMethodSig_Internal_Static_Boolean_MethodBase_MethodBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultBinder>.NativeClassPtr, 100666848);
			DefaultBinder.NativeMethodInfoPtr_SelectMethod_Public_Virtual_Final_MethodBase_BindingFlags_Il2CppReferenceArray_1_MethodBase_Il2CppReferenceArray_1_Type_Il2CppReferenceArray_1_ParameterModifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultBinder>.NativeClassPtr, 100666849);
			DefaultBinder.NativeMethodInfoPtr_CanChangePrimitive_Private_Static_Boolean_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultBinder>.NativeClassPtr, 100666850);
			DefaultBinder.NativeMethodInfoPtr_CanPrimitiveWiden_Private_Static_Boolean_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultBinder>.NativeClassPtr, 100666851);
			DefaultBinder.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultBinder>.NativeClassPtr, 100666852);
		}

		// Token: 0x06001671 RID: 5745 RVA: 0x0008A5EC File Offset: 0x000887EC
		public DefaultBinder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170003C3 RID: 963
		// (get) Token: 0x06001672 RID: 5746 RVA: 0x0008A5F8 File Offset: 0x000887F8
		// (set) Token: 0x06001673 RID: 5747 RVA: 0x0008A623 File Offset: 0x00088823
		public unsafe static Il2CppStructArray<DefaultBinder.Primitives> _primitiveConversions
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DefaultBinder.NativeFieldInfoPtr__primitiveConversions, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<DefaultBinder.Primitives>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DefaultBinder.NativeFieldInfoPtr__primitiveConversions, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001480 RID: 5248
		private static readonly IntPtr NativeFieldInfoPtr__primitiveConversions;

		// Token: 0x04001481 RID: 5249
		private static readonly IntPtr NativeMethodInfoPtr_BindToMethod_Public_Virtual_MethodBase_BindingFlags_Il2CppReferenceArray_1_MethodBase_byref_Il2CppReferenceArray_1_Object_Il2CppReferenceArray_1_ParameterModifier_CultureInfo_Il2CppStringArray_byref_Object_0;

		// Token: 0x04001482 RID: 5250
		private static readonly IntPtr NativeMethodInfoPtr_BindToField_Public_Virtual_FieldInfo_BindingFlags_Il2CppReferenceArray_1_FieldInfo_Object_CultureInfo_0;

		// Token: 0x04001483 RID: 5251
		private static readonly IntPtr NativeMethodInfoPtr_SelectProperty_Public_Virtual_PropertyInfo_BindingFlags_Il2CppReferenceArray_1_PropertyInfo_Type_Il2CppReferenceArray_1_Type_Il2CppReferenceArray_1_ParameterModifier_0;

		// Token: 0x04001484 RID: 5252
		private static readonly IntPtr NativeMethodInfoPtr_ChangeType_Public_Virtual_Object_Object_Type_CultureInfo_0;

		// Token: 0x04001485 RID: 5253
		private static readonly IntPtr NativeMethodInfoPtr_ReorderArgumentArray_Public_Virtual_Void_byref_Il2CppReferenceArray_1_Object_Object_0;

		// Token: 0x04001486 RID: 5254
		private static readonly IntPtr NativeMethodInfoPtr_ExactBinding_Public_Static_MethodBase_Il2CppReferenceArray_1_MethodBase_Il2CppReferenceArray_1_Type_Il2CppReferenceArray_1_ParameterModifier_0;

		// Token: 0x04001487 RID: 5255
		private static readonly IntPtr NativeMethodInfoPtr_ExactPropertyBinding_Public_Static_PropertyInfo_Il2CppReferenceArray_1_PropertyInfo_Type_Il2CppReferenceArray_1_Type_Il2CppReferenceArray_1_ParameterModifier_0;

		// Token: 0x04001488 RID: 5256
		private static readonly IntPtr NativeMethodInfoPtr_FindMostSpecific_Private_Static_Int32_Il2CppReferenceArray_1_ParameterInfo_Il2CppStructArray_1_Int32_Type_Il2CppReferenceArray_1_ParameterInfo_Il2CppStructArray_1_Int32_Type_Il2CppReferenceArray_1_Type_Il2CppReferenceArray_1_Object_0;

		// Token: 0x04001489 RID: 5257
		private static readonly IntPtr NativeMethodInfoPtr_FindMostSpecificType_Private_Static_Int32_Type_Type_Type_0;

		// Token: 0x0400148A RID: 5258
		private static readonly IntPtr NativeMethodInfoPtr_FindMostSpecificMethod_Private_Static_Int32_MethodBase_Il2CppStructArray_1_Int32_Type_MethodBase_Il2CppStructArray_1_Int32_Type_Il2CppReferenceArray_1_Type_Il2CppReferenceArray_1_Object_0;

		// Token: 0x0400148B RID: 5259
		private static readonly IntPtr NativeMethodInfoPtr_FindMostSpecificField_Private_Static_Int32_FieldInfo_FieldInfo_0;

		// Token: 0x0400148C RID: 5260
		private static readonly IntPtr NativeMethodInfoPtr_FindMostSpecificProperty_Private_Static_Int32_PropertyInfo_PropertyInfo_0;

		// Token: 0x0400148D RID: 5261
		private static readonly IntPtr NativeMethodInfoPtr_CompareMethodSigAndName_Internal_Static_Boolean_MethodBase_MethodBase_0;

		// Token: 0x0400148E RID: 5262
		private static readonly IntPtr NativeMethodInfoPtr_GetHierarchyDepth_Internal_Static_Int32_Type_0;

		// Token: 0x0400148F RID: 5263
		private static readonly IntPtr NativeMethodInfoPtr_FindMostDerivedNewSlotMeth_Internal_Static_MethodBase_Il2CppReferenceArray_1_MethodBase_Int32_0;

		// Token: 0x04001490 RID: 5264
		private static readonly IntPtr NativeMethodInfoPtr_ReorderParams_Private_Static_Void_Il2CppStructArray_1_Int32_Il2CppReferenceArray_1_Object_0;

		// Token: 0x04001491 RID: 5265
		private static readonly IntPtr NativeMethodInfoPtr_CreateParamOrder_Private_Static_Boolean_Il2CppStructArray_1_Int32_Il2CppReferenceArray_1_ParameterInfo_Il2CppStringArray_0;

		// Token: 0x04001492 RID: 5266
		private static readonly IntPtr NativeMethodInfoPtr_CanConvertPrimitive_Private_Static_Boolean_RuntimeType_RuntimeType_0;

		// Token: 0x04001493 RID: 5267
		private static readonly IntPtr NativeMethodInfoPtr_CanConvertPrimitiveObjectToType_Private_Static_Boolean_Object_RuntimeType_0;

		// Token: 0x04001494 RID: 5268
		private static readonly IntPtr NativeMethodInfoPtr_CompareMethodSig_Internal_Static_Boolean_MethodBase_MethodBase_0;

		// Token: 0x04001495 RID: 5269
		private static readonly IntPtr NativeMethodInfoPtr_SelectMethod_Public_Virtual_Final_MethodBase_BindingFlags_Il2CppReferenceArray_1_MethodBase_Il2CppReferenceArray_1_Type_Il2CppReferenceArray_1_ParameterModifier_0;

		// Token: 0x04001496 RID: 5270
		private static readonly IntPtr NativeMethodInfoPtr_CanChangePrimitive_Private_Static_Boolean_Type_Type_0;

		// Token: 0x04001497 RID: 5271
		private static readonly IntPtr NativeMethodInfoPtr_CanPrimitiveWiden_Private_Static_Boolean_Type_Type_0;

		// Token: 0x04001498 RID: 5272
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020001D7 RID: 471
		public class BinderState : Object
		{
			// Token: 0x06001674 RID: 5748 RVA: 0x0008A638 File Offset: 0x00088838
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1275976, XrefRangeEnd = 1275978, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe BinderState(Il2CppStructArray<int> argsMap, int originalSize, bool isParamArray)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DefaultBinder.BinderState>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(argsMap);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref originalSize;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isParamArray;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultBinder.BinderState.NativeMethodInfoPtr__ctor_Internal_Void_Il2CppStructArray_1_Int32_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001675 RID: 5749 RVA: 0x0008A6C0 File Offset: 0x000888C0
			// Note: this type is marked as 'beforefieldinit'.
			static BinderState()
			{
				Il2CppClassPointerStore<DefaultBinder.BinderState>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DefaultBinder>.NativeClassPtr, "BinderState");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DefaultBinder.BinderState>.NativeClassPtr);
				DefaultBinder.BinderState.NativeFieldInfoPtr_m_argsMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultBinder.BinderState>.NativeClassPtr, "m_argsMap");
				DefaultBinder.BinderState.NativeFieldInfoPtr_m_originalSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultBinder.BinderState>.NativeClassPtr, "m_originalSize");
				DefaultBinder.BinderState.NativeFieldInfoPtr_m_isParamArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultBinder.BinderState>.NativeClassPtr, "m_isParamArray");
				DefaultBinder.BinderState.NativeMethodInfoPtr__ctor_Internal_Void_Il2CppStructArray_1_Int32_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultBinder.BinderState>.NativeClassPtr, 100666854);
			}

			// Token: 0x06001676 RID: 5750 RVA: 0x0000215C File Offset: 0x0000035C
			public BinderState(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170003C4 RID: 964
			// (get) Token: 0x06001677 RID: 5751 RVA: 0x0008A73C File Offset: 0x0008893C
			// (set) Token: 0x06001678 RID: 5752 RVA: 0x0008A770 File Offset: 0x00088970
			public unsafe Il2CppStructArray<int> m_argsMap
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultBinder.BinderState.NativeFieldInfoPtr_m_argsMap);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultBinder.BinderState.NativeFieldInfoPtr_m_argsMap), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170003C5 RID: 965
			// (get) Token: 0x06001679 RID: 5753 RVA: 0x0008A798 File Offset: 0x00088998
			// (set) Token: 0x0600167A RID: 5754 RVA: 0x0008A7C0 File Offset: 0x000889C0
			public unsafe int m_originalSize
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultBinder.BinderState.NativeFieldInfoPtr_m_originalSize);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultBinder.BinderState.NativeFieldInfoPtr_m_originalSize)) = value;
				}
			}

			// Token: 0x170003C6 RID: 966
			// (get) Token: 0x0600167B RID: 5755 RVA: 0x0008A7E4 File Offset: 0x000889E4
			// (set) Token: 0x0600167C RID: 5756 RVA: 0x0008A80C File Offset: 0x00088A0C
			public unsafe bool m_isParamArray
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultBinder.BinderState.NativeFieldInfoPtr_m_isParamArray);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultBinder.BinderState.NativeFieldInfoPtr_m_isParamArray)) = value;
				}
			}

			// Token: 0x04001499 RID: 5273
			private static readonly IntPtr NativeFieldInfoPtr_m_argsMap;

			// Token: 0x0400149A RID: 5274
			private static readonly IntPtr NativeFieldInfoPtr_m_originalSize;

			// Token: 0x0400149B RID: 5275
			private static readonly IntPtr NativeFieldInfoPtr_m_isParamArray;

			// Token: 0x0400149C RID: 5276
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Il2CppStructArray_1_Int32_Int32_Boolean_0;
		}

		// Token: 0x020001D8 RID: 472
		[Flags]
		public enum Primitives
		{
			// Token: 0x0400149E RID: 5278
			Boolean = 8,
			// Token: 0x0400149F RID: 5279
			Char = 16,
			// Token: 0x040014A0 RID: 5280
			SByte = 32,
			// Token: 0x040014A1 RID: 5281
			Byte = 64,
			// Token: 0x040014A2 RID: 5282
			Int16 = 128,
			// Token: 0x040014A3 RID: 5283
			UInt16 = 256,
			// Token: 0x040014A4 RID: 5284
			Int32 = 512,
			// Token: 0x040014A5 RID: 5285
			UInt32 = 1024,
			// Token: 0x040014A6 RID: 5286
			Int64 = 2048,
			// Token: 0x040014A7 RID: 5287
			UInt64 = 4096,
			// Token: 0x040014A8 RID: 5288
			Single = 8192,
			// Token: 0x040014A9 RID: 5289
			Double = 16384,
			// Token: 0x040014AA RID: 5290
			Decimal = 32768,
			// Token: 0x040014AB RID: 5291
			DateTime = 65536,
			// Token: 0x040014AC RID: 5292
			String = 262144
		}

		// Token: 0x020001D9 RID: 473
		[ObfuscatedName("System.DefaultBinder/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObPr1TyUnique : Object
		{
			// Token: 0x0600167D RID: 5757 RVA: 0x0008A830 File Offset: 0x00088A30
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObPr1TyUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DefaultBinder.ObjectCompilerGeneratedNPrivateSealedObPr1TyUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultBinder.ObjectCompilerGeneratedNPrivateSealedObPr1TyUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600167E RID: 5758 RVA: 0x0008A87C File Offset: 0x00088A7C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1275978, XrefRangeEnd = 1275990, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _SelectProperty_b__2_0(Type t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultBinder.ObjectCompilerGeneratedNPrivateSealedObPr1TyUnique.NativeMethodInfoPtr__SelectProperty_b__2_0_Internal_Boolean_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600167F RID: 5759 RVA: 0x0008A8E4 File Offset: 0x00088AE4
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObPr1TyUnique()
			{
				Il2CppClassPointerStore<DefaultBinder.ObjectCompilerGeneratedNPrivateSealedObPr1TyUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DefaultBinder>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DefaultBinder.ObjectCompilerGeneratedNPrivateSealedObPr1TyUnique>.NativeClassPtr);
				DefaultBinder.ObjectCompilerGeneratedNPrivateSealedObPr1TyUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultBinder.ObjectCompilerGeneratedNPrivateSealedObPr1TyUnique>.NativeClassPtr, "<>9");
				DefaultBinder.ObjectCompilerGeneratedNPrivateSealedObPr1TyUnique.NativeFieldInfoPtr___9__2_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultBinder.ObjectCompilerGeneratedNPrivateSealedObPr1TyUnique>.NativeClassPtr, "<>9__2_0");
				DefaultBinder.ObjectCompilerGeneratedNPrivateSealedObPr1TyUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultBinder.ObjectCompilerGeneratedNPrivateSealedObPr1TyUnique>.NativeClassPtr, 100666856);
				DefaultBinder.ObjectCompilerGeneratedNPrivateSealedObPr1TyUnique.NativeMethodInfoPtr__SelectProperty_b__2_0_Internal_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultBinder.ObjectCompilerGeneratedNPrivateSealedObPr1TyUnique>.NativeClassPtr, 100666857);
			}

			// Token: 0x06001680 RID: 5760 RVA: 0x0000215C File Offset: 0x0000035C
			public ObjectCompilerGeneratedNPrivateSealedObPr1TyUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170003C7 RID: 967
			// (get) Token: 0x06001681 RID: 5761 RVA: 0x0008A960 File Offset: 0x00088B60
			// (set) Token: 0x06001682 RID: 5762 RVA: 0x0008A98B File Offset: 0x00088B8B
			public unsafe static DefaultBinder.ObjectCompilerGeneratedNPrivateSealedObPr1TyUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DefaultBinder.ObjectCompilerGeneratedNPrivateSealedObPr1TyUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DefaultBinder.ObjectCompilerGeneratedNPrivateSealedObPr1TyUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DefaultBinder.ObjectCompilerGeneratedNPrivateSealedObPr1TyUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170003C8 RID: 968
			// (get) Token: 0x06001683 RID: 5763 RVA: 0x0008A9A0 File Offset: 0x00088BA0
			// (set) Token: 0x06001684 RID: 5764 RVA: 0x0008A9CB File Offset: 0x00088BCB
			public unsafe static Predicate<Type> __9__2_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DefaultBinder.ObjectCompilerGeneratedNPrivateSealedObPr1TyUnique.NativeFieldInfoPtr___9__2_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Predicate<Type>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DefaultBinder.ObjectCompilerGeneratedNPrivateSealedObPr1TyUnique.NativeFieldInfoPtr___9__2_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040014AD RID: 5293
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040014AE RID: 5294
			private static readonly IntPtr NativeFieldInfoPtr___9__2_0;

			// Token: 0x040014AF RID: 5295
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040014B0 RID: 5296
			private static readonly IntPtr NativeMethodInfoPtr__SelectProperty_b__2_0_Internal_Boolean_Type_0;
		}
	}
}
