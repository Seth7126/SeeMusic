using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Text.RegularExpressions;
using UnityEngine.UIElements.StyleSheets.Syntax;

namespace UnityEngine.UIElements.StyleSheets
{
	// Token: 0x0200036B RID: 875
	public class BaseStyleMatcher : Object
	{
		// Token: 0x06002F3A RID: 12090 RVA: 0x000DD238 File Offset: 0x000DB438
		[CallerCount(0)]
		public unsafe virtual bool MatchKeyword(string keyword)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(keyword);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseStyleMatcher.NativeMethodInfoPtr_MatchKeyword_Protected_Abstract_Virtual_New_Boolean_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002F3B RID: 12091 RVA: 0x000DD2AC File Offset: 0x000DB4AC
		[CallerCount(0)]
		public unsafe virtual bool MatchNumber()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseStyleMatcher.NativeMethodInfoPtr_MatchNumber_Protected_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002F3C RID: 12092 RVA: 0x000DD308 File Offset: 0x000DB508
		[CallerCount(0)]
		public unsafe virtual bool MatchInteger()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseStyleMatcher.NativeMethodInfoPtr_MatchInteger_Protected_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002F3D RID: 12093 RVA: 0x000DD364 File Offset: 0x000DB564
		[CallerCount(0)]
		public unsafe virtual bool MatchLength()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseStyleMatcher.NativeMethodInfoPtr_MatchLength_Protected_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002F3E RID: 12094 RVA: 0x000DD3C0 File Offset: 0x000DB5C0
		[CallerCount(0)]
		public unsafe virtual bool MatchPercentage()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseStyleMatcher.NativeMethodInfoPtr_MatchPercentage_Protected_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002F3F RID: 12095 RVA: 0x000DD41C File Offset: 0x000DB61C
		[CallerCount(0)]
		public unsafe virtual bool MatchColor()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseStyleMatcher.NativeMethodInfoPtr_MatchColor_Protected_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002F40 RID: 12096 RVA: 0x000DD478 File Offset: 0x000DB678
		[CallerCount(0)]
		public unsafe virtual bool MatchResource()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseStyleMatcher.NativeMethodInfoPtr_MatchResource_Protected_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002F41 RID: 12097 RVA: 0x000DD4D4 File Offset: 0x000DB6D4
		[CallerCount(0)]
		public unsafe virtual bool MatchUrl()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseStyleMatcher.NativeMethodInfoPtr_MatchUrl_Protected_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002F42 RID: 12098 RVA: 0x000DD530 File Offset: 0x000DB730
		[CallerCount(0)]
		public unsafe virtual bool MatchTime()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseStyleMatcher.NativeMethodInfoPtr_MatchTime_Protected_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002F43 RID: 12099 RVA: 0x000DD58C File Offset: 0x000DB78C
		[CallerCount(0)]
		public unsafe virtual bool MatchAngle()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseStyleMatcher.NativeMethodInfoPtr_MatchAngle_Protected_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002F44 RID: 12100 RVA: 0x000DD5E8 File Offset: 0x000DB7E8
		[CallerCount(0)]
		public unsafe virtual bool MatchCustomIdent()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseStyleMatcher.NativeMethodInfoPtr_MatchCustomIdent_Protected_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000EEF RID: 3823
		// (get) Token: 0x06002F45 RID: 12101 RVA: 0x000DD644 File Offset: 0x000DB844
		public unsafe virtual int valueCount
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseStyleMatcher.NativeMethodInfoPtr_get_valueCount_Public_Abstract_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000EF0 RID: 3824
		// (get) Token: 0x06002F46 RID: 12102 RVA: 0x000DD6A0 File Offset: 0x000DB8A0
		public unsafe virtual bool isCurrentVariable
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseStyleMatcher.NativeMethodInfoPtr_get_isCurrentVariable_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000EF1 RID: 3825
		// (get) Token: 0x06002F47 RID: 12103 RVA: 0x000DD6FC File Offset: 0x000DB8FC
		public unsafe virtual bool isCurrentComma
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseStyleMatcher.NativeMethodInfoPtr_get_isCurrentComma_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000EF2 RID: 3826
		// (get) Token: 0x06002F48 RID: 12104 RVA: 0x000DD758 File Offset: 0x000DB958
		public unsafe bool hasCurrent
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseStyleMatcher.NativeMethodInfoPtr_get_hasCurrent_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000EF3 RID: 3827
		// (get) Token: 0x06002F49 RID: 12105 RVA: 0x000DD7A8 File Offset: 0x000DB9A8
		// (set) Token: 0x06002F4A RID: 12106 RVA: 0x000DD7F8 File Offset: 0x000DB9F8
		public unsafe int currentIndex
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseStyleMatcher.NativeMethodInfoPtr_get_currentIndex_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 29394, RefRangeEnd = 29396, XrefRangeStart = 29394, XrefRangeEnd = 29396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseStyleMatcher.NativeMethodInfoPtr_set_currentIndex_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000EF4 RID: 3828
		// (get) Token: 0x06002F4B RID: 12107 RVA: 0x000DD84C File Offset: 0x000DBA4C
		// (set) Token: 0x06002F4C RID: 12108 RVA: 0x000DD89C File Offset: 0x000DBA9C
		public unsafe int matchedVariableCount
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseStyleMatcher.NativeMethodInfoPtr_get_matchedVariableCount_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseStyleMatcher.NativeMethodInfoPtr_set_matchedVariableCount_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002F4D RID: 12109 RVA: 0x000DD8F0 File Offset: 0x000DBAF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 675857, XrefRangeEnd = 675861, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Initialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseStyleMatcher.NativeMethodInfoPtr_Initialize_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F4E RID: 12110 RVA: 0x000DD934 File Offset: 0x000DBB34
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 675861, RefRangeEnd = 675863, XrefRangeStart = 675861, XrefRangeEnd = 675861, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MoveNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseStyleMatcher.NativeMethodInfoPtr_MoveNext_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F4F RID: 12111 RVA: 0x000DD978 File Offset: 0x000DBB78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 675863, XrefRangeEnd = 675878, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SaveContext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseStyleMatcher.NativeMethodInfoPtr_SaveContext_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F50 RID: 12112 RVA: 0x000DD9BC File Offset: 0x000DBBBC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 675881, RefRangeEnd = 675883, XrefRangeStart = 675878, XrefRangeEnd = 675881, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RestoreContext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseStyleMatcher.NativeMethodInfoPtr_RestoreContext_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F51 RID: 12113 RVA: 0x000DDA00 File Offset: 0x000DBC00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 675883, XrefRangeEnd = 675887, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DropContext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseStyleMatcher.NativeMethodInfoPtr_DropContext_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F52 RID: 12114 RVA: 0x000DDA44 File Offset: 0x000DBC44
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 675898, RefRangeEnd = 675906, XrefRangeStart = 675887, XrefRangeEnd = 675898, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Match(UnityEngine.UIElements.StyleSheets.Syntax.Expression exp)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(exp);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseStyleMatcher.NativeMethodInfoPtr_Match_Protected_Boolean_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002F53 RID: 12115 RVA: 0x000DDAAC File Offset: 0x000DBCAC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 675909, RefRangeEnd = 675912, XrefRangeStart = 675906, XrefRangeEnd = 675909, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MatchExpression(UnityEngine.UIElements.StyleSheets.Syntax.Expression exp)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(exp);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseStyleMatcher.NativeMethodInfoPtr_MatchExpression_Private_Boolean_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002F54 RID: 12116 RVA: 0x000DDB14 File Offset: 0x000DBD14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 675912, XrefRangeEnd = 675915, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MatchExpressionWithMultiplier(UnityEngine.UIElements.StyleSheets.Syntax.Expression exp)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(exp);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseStyleMatcher.NativeMethodInfoPtr_MatchExpressionWithMultiplier_Private_Boolean_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002F55 RID: 12117 RVA: 0x000DDB7C File Offset: 0x000DBD7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 675915, XrefRangeEnd = 675924, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MatchGroup(UnityEngine.UIElements.StyleSheets.Syntax.Expression exp)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(exp);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseStyleMatcher.NativeMethodInfoPtr_MatchGroup_Private_Boolean_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002F56 RID: 12118 RVA: 0x000DDBE4 File Offset: 0x000DBDE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 675924, XrefRangeEnd = 675955, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MatchCombinator(UnityEngine.UIElements.StyleSheets.Syntax.Expression exp)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(exp);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseStyleMatcher.NativeMethodInfoPtr_MatchCombinator_Private_Boolean_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002F57 RID: 12119 RVA: 0x000DDC4C File Offset: 0x000DBE4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 675955, XrefRangeEnd = 675961, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MatchOr(UnityEngine.UIElements.StyleSheets.Syntax.Expression exp)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(exp);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseStyleMatcher.NativeMethodInfoPtr_MatchOr_Private_Boolean_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002F58 RID: 12120 RVA: 0x000DDCB4 File Offset: 0x000DBEB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 675961, XrefRangeEnd = 675962, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MatchOrOr(UnityEngine.UIElements.StyleSheets.Syntax.Expression exp)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(exp);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseStyleMatcher.NativeMethodInfoPtr_MatchOrOr_Private_Boolean_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002F59 RID: 12121 RVA: 0x000DDD1C File Offset: 0x000DBF1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 675962, XrefRangeEnd = 675963, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MatchAndAnd(UnityEngine.UIElements.StyleSheets.Syntax.Expression exp)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(exp);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseStyleMatcher.NativeMethodInfoPtr_MatchAndAnd_Private_Boolean_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002F5A RID: 12122 RVA: 0x000DDD84 File Offset: 0x000DBF84
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 675975, RefRangeEnd = 675979, XrefRangeStart = 675963, XrefRangeEnd = 675975, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int MatchMany(UnityEngine.UIElements.StyleSheets.Syntax.Expression exp)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(exp);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseStyleMatcher.NativeMethodInfoPtr_MatchMany_Private_Int32_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002F5B RID: 12123 RVA: 0x000DDDEC File Offset: 0x000DBFEC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 675987, RefRangeEnd = 675988, XrefRangeStart = 675979, XrefRangeEnd = 675987, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int MatchManyByOrder(UnityEngine.UIElements.StyleSheets.Syntax.Expression exp, int* matchOrder)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(exp);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(matchOrder);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseStyleMatcher.NativeMethodInfoPtr_MatchManyByOrder_Private_Int32_Expression_ptr_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002F5C RID: 12124 RVA: 0x000DDE6C File Offset: 0x000DC06C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 675988, XrefRangeEnd = 675990, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MatchJuxtaposition(UnityEngine.UIElements.StyleSheets.Syntax.Expression exp)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(exp);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseStyleMatcher.NativeMethodInfoPtr_MatchJuxtaposition_Private_Boolean_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002F5D RID: 12125 RVA: 0x000DDED4 File Offset: 0x000DC0D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 675990, RefRangeEnd = 675991, XrefRangeStart = 675990, XrefRangeEnd = 675990, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MatchDataType(UnityEngine.UIElements.StyleSheets.Syntax.Expression exp)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(exp);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseStyleMatcher.NativeMethodInfoPtr_MatchDataType_Private_Boolean_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002F5E RID: 12126 RVA: 0x000DDF3C File Offset: 0x000DC13C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 675991, XrefRangeEnd = 676000, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BaseStyleMatcher()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BaseStyleMatcher>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseStyleMatcher.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F5F RID: 12127 RVA: 0x000DDF88 File Offset: 0x000DC188
		// Note: this type is marked as 'beforefieldinit'.
		static BaseStyleMatcher()
		{
			Il2CppClassPointerStore<BaseStyleMatcher>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.StyleSheets", "BaseStyleMatcher");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BaseStyleMatcher>.NativeClassPtr);
			BaseStyleMatcher.NativeFieldInfoPtr_s_CustomIdentRegex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseStyleMatcher>.NativeClassPtr, "s_CustomIdentRegex");
			BaseStyleMatcher.NativeFieldInfoPtr_m_ContextStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseStyleMatcher>.NativeClassPtr, "m_ContextStack");
			BaseStyleMatcher.NativeFieldInfoPtr_m_CurrentContext = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseStyleMatcher>.NativeClassPtr, "m_CurrentContext");
			BaseStyleMatcher.NativeMethodInfoPtr_MatchKeyword_Protected_Abstract_Virtual_New_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseStyleMatcher>.NativeClassPtr, 100668605);
			BaseStyleMatcher.NativeMethodInfoPtr_MatchNumber_Protected_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseStyleMatcher>.NativeClassPtr, 100668606);
			BaseStyleMatcher.NativeMethodInfoPtr_MatchInteger_Protected_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseStyleMatcher>.NativeClassPtr, 100668607);
			BaseStyleMatcher.NativeMethodInfoPtr_MatchLength_Protected_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseStyleMatcher>.NativeClassPtr, 100668608);
			BaseStyleMatcher.NativeMethodInfoPtr_MatchPercentage_Protected_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseStyleMatcher>.NativeClassPtr, 100668609);
			BaseStyleMatcher.NativeMethodInfoPtr_MatchColor_Protected_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseStyleMatcher>.NativeClassPtr, 100668610);
			BaseStyleMatcher.NativeMethodInfoPtr_MatchResource_Protected_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseStyleMatcher>.NativeClassPtr, 100668611);
			BaseStyleMatcher.NativeMethodInfoPtr_MatchUrl_Protected_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseStyleMatcher>.NativeClassPtr, 100668612);
			BaseStyleMatcher.NativeMethodInfoPtr_MatchTime_Protected_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseStyleMatcher>.NativeClassPtr, 100668613);
			BaseStyleMatcher.NativeMethodInfoPtr_MatchAngle_Protected_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseStyleMatcher>.NativeClassPtr, 100668614);
			BaseStyleMatcher.NativeMethodInfoPtr_MatchCustomIdent_Protected_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseStyleMatcher>.NativeClassPtr, 100668615);
			BaseStyleMatcher.NativeMethodInfoPtr_get_valueCount_Public_Abstract_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseStyleMatcher>.NativeClassPtr, 100668616);
			BaseStyleMatcher.NativeMethodInfoPtr_get_isCurrentVariable_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseStyleMatcher>.NativeClassPtr, 100668617);
			BaseStyleMatcher.NativeMethodInfoPtr_get_isCurrentComma_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseStyleMatcher>.NativeClassPtr, 100668618);
			BaseStyleMatcher.NativeMethodInfoPtr_get_hasCurrent_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseStyleMatcher>.NativeClassPtr, 100668619);
			BaseStyleMatcher.NativeMethodInfoPtr_get_currentIndex_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseStyleMatcher>.NativeClassPtr, 100668620);
			BaseStyleMatcher.NativeMethodInfoPtr_set_currentIndex_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseStyleMatcher>.NativeClassPtr, 100668621);
			BaseStyleMatcher.NativeMethodInfoPtr_get_matchedVariableCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseStyleMatcher>.NativeClassPtr, 100668622);
			BaseStyleMatcher.NativeMethodInfoPtr_set_matchedVariableCount_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseStyleMatcher>.NativeClassPtr, 100668623);
			BaseStyleMatcher.NativeMethodInfoPtr_Initialize_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseStyleMatcher>.NativeClassPtr, 100668624);
			BaseStyleMatcher.NativeMethodInfoPtr_MoveNext_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseStyleMatcher>.NativeClassPtr, 100668625);
			BaseStyleMatcher.NativeMethodInfoPtr_SaveContext_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseStyleMatcher>.NativeClassPtr, 100668626);
			BaseStyleMatcher.NativeMethodInfoPtr_RestoreContext_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseStyleMatcher>.NativeClassPtr, 100668627);
			BaseStyleMatcher.NativeMethodInfoPtr_DropContext_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseStyleMatcher>.NativeClassPtr, 100668628);
			BaseStyleMatcher.NativeMethodInfoPtr_Match_Protected_Boolean_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseStyleMatcher>.NativeClassPtr, 100668629);
			BaseStyleMatcher.NativeMethodInfoPtr_MatchExpression_Private_Boolean_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseStyleMatcher>.NativeClassPtr, 100668630);
			BaseStyleMatcher.NativeMethodInfoPtr_MatchExpressionWithMultiplier_Private_Boolean_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseStyleMatcher>.NativeClassPtr, 100668631);
			BaseStyleMatcher.NativeMethodInfoPtr_MatchGroup_Private_Boolean_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseStyleMatcher>.NativeClassPtr, 100668632);
			BaseStyleMatcher.NativeMethodInfoPtr_MatchCombinator_Private_Boolean_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseStyleMatcher>.NativeClassPtr, 100668633);
			BaseStyleMatcher.NativeMethodInfoPtr_MatchOr_Private_Boolean_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseStyleMatcher>.NativeClassPtr, 100668634);
			BaseStyleMatcher.NativeMethodInfoPtr_MatchOrOr_Private_Boolean_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseStyleMatcher>.NativeClassPtr, 100668635);
			BaseStyleMatcher.NativeMethodInfoPtr_MatchAndAnd_Private_Boolean_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseStyleMatcher>.NativeClassPtr, 100668636);
			BaseStyleMatcher.NativeMethodInfoPtr_MatchMany_Private_Int32_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseStyleMatcher>.NativeClassPtr, 100668637);
			BaseStyleMatcher.NativeMethodInfoPtr_MatchManyByOrder_Private_Int32_Expression_ptr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseStyleMatcher>.NativeClassPtr, 100668638);
			BaseStyleMatcher.NativeMethodInfoPtr_MatchJuxtaposition_Private_Boolean_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseStyleMatcher>.NativeClassPtr, 100668639);
			BaseStyleMatcher.NativeMethodInfoPtr_MatchDataType_Private_Boolean_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseStyleMatcher>.NativeClassPtr, 100668640);
			BaseStyleMatcher.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseStyleMatcher>.NativeClassPtr, 100668641);
		}

		// Token: 0x06002F60 RID: 12128 RVA: 0x000022B4 File Offset: 0x000004B4
		public BaseStyleMatcher(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000EEC RID: 3820
		// (get) Token: 0x06002F61 RID: 12129 RVA: 0x000DE2D8 File Offset: 0x000DC4D8
		// (set) Token: 0x06002F62 RID: 12130 RVA: 0x000DE303 File Offset: 0x000DC503
		public unsafe static Regex s_CustomIdentRegex
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseStyleMatcher.NativeFieldInfoPtr_s_CustomIdentRegex, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Regex>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseStyleMatcher.NativeFieldInfoPtr_s_CustomIdentRegex, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000EED RID: 3821
		// (get) Token: 0x06002F63 RID: 12131 RVA: 0x000DE318 File Offset: 0x000DC518
		// (set) Token: 0x06002F64 RID: 12132 RVA: 0x000DE34C File Offset: 0x000DC54C
		public unsafe Stack<BaseStyleMatcher.MatchContext> m_ContextStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseStyleMatcher.NativeFieldInfoPtr_m_ContextStack);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stack<BaseStyleMatcher.MatchContext>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseStyleMatcher.NativeFieldInfoPtr_m_ContextStack), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000EEE RID: 3822
		// (get) Token: 0x06002F65 RID: 12133 RVA: 0x000DE374 File Offset: 0x000DC574
		// (set) Token: 0x06002F66 RID: 12134 RVA: 0x000DE39C File Offset: 0x000DC59C
		public unsafe BaseStyleMatcher.MatchContext m_CurrentContext
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseStyleMatcher.NativeFieldInfoPtr_m_CurrentContext);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseStyleMatcher.NativeFieldInfoPtr_m_CurrentContext)) = value;
			}
		}

		// Token: 0x0400217A RID: 8570
		private static readonly IntPtr NativeFieldInfoPtr_s_CustomIdentRegex;

		// Token: 0x0400217B RID: 8571
		private static readonly IntPtr NativeFieldInfoPtr_m_ContextStack;

		// Token: 0x0400217C RID: 8572
		private static readonly IntPtr NativeFieldInfoPtr_m_CurrentContext;

		// Token: 0x0400217D RID: 8573
		private static readonly IntPtr NativeMethodInfoPtr_MatchKeyword_Protected_Abstract_Virtual_New_Boolean_String_0;

		// Token: 0x0400217E RID: 8574
		private static readonly IntPtr NativeMethodInfoPtr_MatchNumber_Protected_Abstract_Virtual_New_Boolean_0;

		// Token: 0x0400217F RID: 8575
		private static readonly IntPtr NativeMethodInfoPtr_MatchInteger_Protected_Abstract_Virtual_New_Boolean_0;

		// Token: 0x04002180 RID: 8576
		private static readonly IntPtr NativeMethodInfoPtr_MatchLength_Protected_Abstract_Virtual_New_Boolean_0;

		// Token: 0x04002181 RID: 8577
		private static readonly IntPtr NativeMethodInfoPtr_MatchPercentage_Protected_Abstract_Virtual_New_Boolean_0;

		// Token: 0x04002182 RID: 8578
		private static readonly IntPtr NativeMethodInfoPtr_MatchColor_Protected_Abstract_Virtual_New_Boolean_0;

		// Token: 0x04002183 RID: 8579
		private static readonly IntPtr NativeMethodInfoPtr_MatchResource_Protected_Abstract_Virtual_New_Boolean_0;

		// Token: 0x04002184 RID: 8580
		private static readonly IntPtr NativeMethodInfoPtr_MatchUrl_Protected_Abstract_Virtual_New_Boolean_0;

		// Token: 0x04002185 RID: 8581
		private static readonly IntPtr NativeMethodInfoPtr_MatchTime_Protected_Abstract_Virtual_New_Boolean_0;

		// Token: 0x04002186 RID: 8582
		private static readonly IntPtr NativeMethodInfoPtr_MatchAngle_Protected_Abstract_Virtual_New_Boolean_0;

		// Token: 0x04002187 RID: 8583
		private static readonly IntPtr NativeMethodInfoPtr_MatchCustomIdent_Protected_Abstract_Virtual_New_Boolean_0;

		// Token: 0x04002188 RID: 8584
		private static readonly IntPtr NativeMethodInfoPtr_get_valueCount_Public_Abstract_Virtual_New_get_Int32_0;

		// Token: 0x04002189 RID: 8585
		private static readonly IntPtr NativeMethodInfoPtr_get_isCurrentVariable_Public_Abstract_Virtual_New_get_Boolean_0;

		// Token: 0x0400218A RID: 8586
		private static readonly IntPtr NativeMethodInfoPtr_get_isCurrentComma_Public_Abstract_Virtual_New_get_Boolean_0;

		// Token: 0x0400218B RID: 8587
		private static readonly IntPtr NativeMethodInfoPtr_get_hasCurrent_Public_get_Boolean_0;

		// Token: 0x0400218C RID: 8588
		private static readonly IntPtr NativeMethodInfoPtr_get_currentIndex_Public_get_Int32_0;

		// Token: 0x0400218D RID: 8589
		private static readonly IntPtr NativeMethodInfoPtr_set_currentIndex_Public_set_Void_Int32_0;

		// Token: 0x0400218E RID: 8590
		private static readonly IntPtr NativeMethodInfoPtr_get_matchedVariableCount_Public_get_Int32_0;

		// Token: 0x0400218F RID: 8591
		private static readonly IntPtr NativeMethodInfoPtr_set_matchedVariableCount_Public_set_Void_Int32_0;

		// Token: 0x04002190 RID: 8592
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Protected_Void_0;

		// Token: 0x04002191 RID: 8593
		private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Public_Void_0;

		// Token: 0x04002192 RID: 8594
		private static readonly IntPtr NativeMethodInfoPtr_SaveContext_Public_Void_0;

		// Token: 0x04002193 RID: 8595
		private static readonly IntPtr NativeMethodInfoPtr_RestoreContext_Public_Void_0;

		// Token: 0x04002194 RID: 8596
		private static readonly IntPtr NativeMethodInfoPtr_DropContext_Public_Void_0;

		// Token: 0x04002195 RID: 8597
		private static readonly IntPtr NativeMethodInfoPtr_Match_Protected_Boolean_Expression_0;

		// Token: 0x04002196 RID: 8598
		private static readonly IntPtr NativeMethodInfoPtr_MatchExpression_Private_Boolean_Expression_0;

		// Token: 0x04002197 RID: 8599
		private static readonly IntPtr NativeMethodInfoPtr_MatchExpressionWithMultiplier_Private_Boolean_Expression_0;

		// Token: 0x04002198 RID: 8600
		private static readonly IntPtr NativeMethodInfoPtr_MatchGroup_Private_Boolean_Expression_0;

		// Token: 0x04002199 RID: 8601
		private static readonly IntPtr NativeMethodInfoPtr_MatchCombinator_Private_Boolean_Expression_0;

		// Token: 0x0400219A RID: 8602
		private static readonly IntPtr NativeMethodInfoPtr_MatchOr_Private_Boolean_Expression_0;

		// Token: 0x0400219B RID: 8603
		private static readonly IntPtr NativeMethodInfoPtr_MatchOrOr_Private_Boolean_Expression_0;

		// Token: 0x0400219C RID: 8604
		private static readonly IntPtr NativeMethodInfoPtr_MatchAndAnd_Private_Boolean_Expression_0;

		// Token: 0x0400219D RID: 8605
		private static readonly IntPtr NativeMethodInfoPtr_MatchMany_Private_Int32_Expression_0;

		// Token: 0x0400219E RID: 8606
		private static readonly IntPtr NativeMethodInfoPtr_MatchManyByOrder_Private_Int32_Expression_ptr_Int32_0;

		// Token: 0x0400219F RID: 8607
		private static readonly IntPtr NativeMethodInfoPtr_MatchJuxtaposition_Private_Boolean_Expression_0;

		// Token: 0x040021A0 RID: 8608
		private static readonly IntPtr NativeMethodInfoPtr_MatchDataType_Private_Boolean_Expression_0;

		// Token: 0x040021A1 RID: 8609
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x0200036C RID: 876
		[StructLayout(2)]
		public struct MatchContext
		{
			// Token: 0x06002F67 RID: 12135 RVA: 0x000DE3C0 File Offset: 0x000DC5C0
			// Note: this type is marked as 'beforefieldinit'.
			static MatchContext()
			{
				Il2CppClassPointerStore<BaseStyleMatcher.MatchContext>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<BaseStyleMatcher>.NativeClassPtr, "MatchContext");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BaseStyleMatcher.MatchContext>.NativeClassPtr);
				BaseStyleMatcher.MatchContext.NativeFieldInfoPtr_valueIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseStyleMatcher.MatchContext>.NativeClassPtr, "valueIndex");
				BaseStyleMatcher.MatchContext.NativeFieldInfoPtr_matchedVariableCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseStyleMatcher.MatchContext>.NativeClassPtr, "matchedVariableCount");
			}

			// Token: 0x06002F68 RID: 12136 RVA: 0x000DE413 File Offset: 0x000DC613
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<BaseStyleMatcher.MatchContext>.NativeClassPtr, ref this));
			}

			// Token: 0x040021A2 RID: 8610
			private static readonly IntPtr NativeFieldInfoPtr_valueIndex;

			// Token: 0x040021A3 RID: 8611
			private static readonly IntPtr NativeFieldInfoPtr_matchedVariableCount;

			// Token: 0x040021A4 RID: 8612
			[FieldOffset(0)]
			public int valueIndex;

			// Token: 0x040021A5 RID: 8613
			[FieldOffset(4)]
			public int matchedVariableCount;
		}
	}
}
